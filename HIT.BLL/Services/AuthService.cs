using BCrypt.Net;
using DocumentFormat.OpenXml.Spreadsheet;
using HIT.BLL.Exceptions;
using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.RoleListMaster;
using HIT.Common.DTOs;
using HIT.Common.DTOs.Auth;
using HIT.Common.DTOs.Employee;
using HIT.Common.Helpers;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Interfaces.ModuleMaster;
using HIT.DAL.Interfaces.Subscription;
using HIT.DAL.Models;
using HIT.DAL.Models.EmployeeEntity;
using HIT.DAL.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Reflection;
using System.Security.Claims;
using System.Text.Json;
using System.Text.RegularExpressions;
using Twilio.Jwt.AccessToken;

namespace HIT.BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IOTPRepository _otpRepo;
        private readonly ITokenHelper _tokenHelper;
        private readonly ILogger<AuthService> _logger;
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly ISubscriptionRepository subscriptionRepository;
        private readonly ITokenManager _tokenManager;
        private readonly GeoLocationService _geoService;
        private readonly IHttpContextAccessor _httpContext;
        private readonly IModuleRepository _moduleRepo;
        private readonly IPermissionRepository _permissionRepo;
       private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IRoleService _roleService;
        public readonly ISubscriptionRepository _subscriptionRepo;


        private const string PhonePattern = @"^[6-9]\d{9}$";
        private const string PhoneWithCountryCodePattern = @"^\+91[6-9]\d{9}$";
        private const string EmailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        public AuthService(
            IUserRepository userRepo,
            IOTPRepository otpRepo,
            ITokenHelper tokenHelper,
            IEmailService emailService,
            ISmsService smsService,
            ICloudinaryService cloudinaryService,
            GeoLocationService geoService,
            IHttpContextAccessor httpContext,
            ILogger<AuthService> logger,
             IModuleRepository moduleRepo, 
             ISubscriptionRepository subscriptionRepository,
    IPermissionRepository permissionRepo ,  
    IHttpContextAccessor httpContextAccessor,
    ISubscriptionRepository subscriptionRepo,
    IRoleService roleService ,


            ITokenManager tokenManager)
        {
            _userRepo = userRepo;
            _otpRepo = otpRepo;
            _tokenHelper = tokenHelper;
            _emailService = emailService;
            _subscriptionRepo= subscriptionRepo;
            _smsService = smsService;
            _cloudinaryService = cloudinaryService;
            _tokenManager = tokenManager;
            _geoService = geoService;
            _logger= logger;
            _httpContext = httpContext;
            _subscriptionRepo = subscriptionRepo;
            _moduleRepo = moduleRepo;               
            _permissionRepo = permissionRepo;    
            _httpContextAccessor = httpContextAccessor;
            _roleService = roleService;

        }

        public async Task<SignupResponse> SignupAsync(SignupRequest request)
        {
            try
            {
                request.EmailOrPhone = NormalizePhone(request.EmailOrPhone);

                // 0️⃣ Check if user exists
                var existingUser = await _userRepo.GetByEmailOrPhoneAsync(request.EmailOrPhone);
                if (existingUser != null)
                    throw new Exception("User already exists.");

                // 1️⃣ Validate input
                var isEmail = Regex.IsMatch(request.EmailOrPhone, EmailPattern);
                var isPhone = Regex.IsMatch(request.EmailOrPhone, PhoneWithCountryCodePattern);

                if (!isEmail && !isPhone)
                    throw new Exception("Invalid email or phone number format.");

                if (!Regex.IsMatch(request.Password, @"^(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{6,}$"))
                    throw new Exception("Password must be at least 6 characters, contain one uppercase letter, one number, and one special character.");

                // 2️⃣ Hash password
                var hash = BCrypt.Net.BCrypt.HashPassword(request.Password);

                // 3️⃣ Create user
                var newUser = new User
                {
                    Name = request.Name,
                    EmailOrPhone = request.EmailOrPhone,
                    PasswordHash = hash,
                    Role = request.Role.ToString(),
                    IsVerified = false,
                    CreatedAt = DateTime.UtcNow
                };
                var createdUser = await _userRepo.CreateUserAsync(newUser);

                // 4️⃣ Save trial
                await _userRepo.SaveTrialAsync(new UserTrial
                {
                    UserId = createdUser.UserId,
                    TrialStart = DateTime.UtcNow,
                    TrialEnd = DateTime.UtcNow.AddDays(7)
                });

                // 5️⃣ Generate OTP
                var otp = new Random().Next(1000, 9999).ToString();
                await _otpRepo.SaveOtpAsync(request.EmailOrPhone, otp);

                // 6️⃣ Prepare Email & SMS
                var htmlEmail = $@"
<html>
<body style='font-family:Arial,sans-serif; color:#333; line-height:1.5;'>
  <div style='border:2px solid #2196F3; padding:20px; border-radius:10px; max-width:600px; margin:auto; background:#f9f9f9;'>
    <h2 style='color:#2196F3;'>🚀 Welcome to DigiPay!</h2>
    <p>Hi <strong>{createdUser.Name}</strong>,</p>
    <p>Thank you for signing up! To complete your registration, please verify your account using the OTP below:</p>
    <p style='font-size:24px; font-weight:bold; color:#2196F3; text-align:center;'>{otp}</p>
    <p style='font-size:12px; color:#555;'>This OTP is valid for 10 minutes.</p>
    <p>Enjoy your trial period of 7 days! 🎉</p>
    <p>Thanks,<br/>The DigiPay Team</p>
  </div>
</body>
</html>
";

                var smsMsg = $@"
Hi {createdUser.Name}, welcome to DigiPay! 🎉
Your OTP is {otp}.
It expires in 10 mins. Use it to verify your account.
";

                // 7️⃣ Send email or SMS
                if (isEmail)
                {
                    await _emailService.SendEmailAsyncHtml(createdUser.EmailOrPhone, "Verify Your DigiPay Account", htmlEmail, isHtml: true);
                }
                else if (isPhone)
                {
                    await _smsService.SendCustomSmsAsync(createdUser.EmailOrPhone, smsMsg);
                }

                // 8️⃣ Return response
                return new SignupResponse
                {
                    User = new UserDTO
                    {
                        UserId = createdUser.UserId,
                        Name = createdUser.Name,
                        EmailOrPhone = createdUser.EmailOrPhone,
                        Role = createdUser.Role,
                        IsVerified = false,
                        CreatedAt = createdUser.CreatedAt
                    },
                    Message = $"OTP sent to {request.EmailOrPhone}. Check your inbox or SMS to verify your account!"
                };
            }
            catch (Exception ex)
            {
                // Log the exception (optional, recommended)
                _logger.LogError(ex, "Error during user signup for {EmailOrPhone}", request.EmailOrPhone);

                // Return a friendly message instead of throwing raw exception
                return new SignupResponse
                {
                    User = null,
                    Message = $"Signup failed: {ex.Message}"
                };
            }
        }

        public async Task<UserLoginResponse> SuperAdminCreateUserAsync(SuperAdminCreateUserRequest request)
        {
            // 0️⃣ Get the name of the user creating this account from token
            var userName = _httpContextAccessor.HttpContext?.User?
                             .Claims.FirstOrDefault(c =>
                                 c.Type == ClaimTypes.Name ||
                                 c.Type == "name" || c.Type.EndsWith("/name"))?.Value
                             ?? "Admin"; // fallback if claim missing

            int companyId = GetCurrentCompanyId();
            var normalizedEmailOrPhone = NormalizePhone(request.EmailOrPhone);
            request.EmailOrPhone = normalizedEmailOrPhone;

            // 1️⃣ Check if user exists
            var existingUser = await _userRepo.GetByEmailOrPhoneAsync(normalizedEmailOrPhone);
            if (existingUser != null)
                throw new Exception("User already exists.");
            var allRoles = await _roleService.GetAllRolesAsync();
            var validRoleNames = allRoles.Select(r => r.RoleName).ToList(); // Assuming RoleName is the property

            if (!validRoleNames.Contains(request.Role, StringComparer.OrdinalIgnoreCase))
            {
                throw new Exception($"Invalid role '{request.Role}'. Available roles: {string.Join(", ", validRoleNames)}");
            }
            // 2️⃣ Validate input
            var isEmail = Regex.IsMatch(normalizedEmailOrPhone, EmailPattern);
            var isPhone = Regex.IsMatch(normalizedEmailOrPhone, PhoneWithCountryCodePattern);

            if (!isEmail && !isPhone)
                throw new Exception("Invalid email or phone number.");

            if (!Regex.IsMatch(request.Password, @"^(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&]).{6,}$"))
                throw new Exception("Password must contain min 6 chars, 1 uppercase, 1 number, 1 special char.");

            // 3️⃣ Hash password
            var hash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            // 4️⃣ Create user (auto-verified)
            var newUser = new User
            {
                Name = request.Name,
                EmailOrPhone = normalizedEmailOrPhone,
                PasswordHash = hash,
                CompanyId = companyId,
                Role = request.Role,
                IsVerified = true,
                CreatedAt = DateTime.UtcNow
            };

            var createdUser = await _userRepo.CreateUserAsyncw(newUser);

            // 5️⃣ Generate JWT
            var token = _tokenHelper.GenerateJwt(createdUser);

            // 7️⃣ Prepare Email & SMS
            var htmlEmail = $@"
<html>
<body style='font-family:Arial,sans-serif; color:#333; line-height:1.5;'>
  <div style='border:2px solid #4CAF50; padding:20px; border-radius:10px; max-width:600px; margin:auto;'>
    <h2 style='color:#4CAF50;'>✨ Welcome to DigiPay ✨</h2>
    <p>Hi <strong>{createdUser.Name}</strong>,</p>
    <p>Your account has been successfully created by <strong>{userName}</strong> with role <strong>{createdUser.Role}</strong>.</p>
    <p>Here are your login details:</p>
    <table style='width:100%; border-collapse:collapse;'>
      <tr>
        <td style='padding:8px;'><strong>Username:</strong></td>
        <td style='padding:8px;'>{createdUser.EmailOrPhone}</td>
      </tr>
      <tr>
        <td style='padding:8px;'><strong>Password:</strong></td>
        <td style='padding:8px;'>{request.Password}</td>
      </tr>
      <tr>
        <td style='padding:8px;'><strong>Role:</strong></td>
        <td style='padding:8px;'>{createdUser.Role}</td>
      </tr>
    </table>
    <p style='color:red;'><strong>⚠️ Please change your password after your first login for security.</strong></p>
    <p>Thank you,<br/>DigiPay Team</p>
  </div>
</body>
</html>
";


            var smsMsg = $@"
Hi {createdUser.Name}, your DigiPay account has been created by {userName}.
Username: {createdUser.EmailOrPhone}
Password: {request.Password}
Please change your password on first login.
";

            // 7️⃣ Send email or SMS
            if (isEmail)
            {
                await _emailService.SendEmailAsyncHtml(createdUser.EmailOrPhone, "Your DigiPay Account Details", htmlEmail, isHtml: true);
            }
            else if (isPhone)
            {
                await _smsService.SendCustomSmsAsync(createdUser.EmailOrPhone, smsMsg);
            }

            // 8️⃣ Return login response
            return new UserLoginResponse
            {
                User = new UserDTO
                {
                    UserId = createdUser.UserId,
                    Name = createdUser.Name,
                    EmailOrPhone = createdUser.EmailOrPhone,
                    Role = createdUser.Role,
                    IsVerified = createdUser.IsVerified,
                    CreatedAt = createdUser.CreatedAt,
                    CompanyId = createdUser.CompanyId
                },
                Token = token,
                Message = $"User created successfully by {userName}. Credentials sent."
            };
        }



        public async Task<BaseResponse> ForgotPasswordAsync(ForgotPasswordRequest request)
        {
            request.EmailOrPhone = NormalizePhone(request.EmailOrPhone);

            var user = await _userRepo.GetByEmailOrPhoneAsync(request.EmailOrPhone)
                ?? throw new Exception("User not found.");

            var otp = new Random().Next(1000, 9999).ToString();
            await _otpRepo.SaveOtpAsync(request.EmailOrPhone, otp);

            if (Regex.IsMatch(request.EmailOrPhone, PhoneWithCountryCodePattern))
                await _smsService.SendSmsAsync(request.EmailOrPhone);
            else
                await _emailService.SendEmailAsync(
                    request.EmailOrPhone,
                    "Reset Password OTP",
                    $"<p>🔐 Your password reset OTP is: <strong>{otp}</strong></p>"
                );

            return new BaseResponse { Message = "OTP sent for password reset." };
        }

        public async Task<AuthResponse> VerifyOtpAsync(OtpVerifyRequest request)
        {
            try
            {
                request.EmailOrPhone = NormalizePhone(request.EmailOrPhone);
                var isPhone = Regex.IsMatch(request.EmailOrPhone, PhoneWithCountryCodePattern);

                // 1️⃣ Validate OTP
                bool isValid = isPhone
                    ? await _smsService.VerifyOtpAsync(request.EmailOrPhone, request.Otp)
                    : await _otpRepo.ValidateOtpAsync(request.EmailOrPhone, request.Otp);

                if (!isValid)
                    throw new Exception("Invalid or expired OTP.");

                if (!isPhone)
                    await _otpRepo.MarkOtpUsedAsync(request.EmailOrPhone, request.Otp);

                // 2️⃣ Get user
                var user = await _userRepo.GetByEmailOrPhoneAsync(request.EmailOrPhone)
                    ?? throw new Exception("User not found.");

                // 3️⃣ Check subscription status
                var subscription = await _subscriptionRepo.GetSubscriptionsByUserIdAsync(user.UserId);
                bool subscriptionActive = subscription != null;
                string subscriptionMessage = subscriptionActive
                    ? "Your subscription is active."
                    : "You do not have an active subscription. Please subscribe.";

                // 4️⃣ If user already verified
                if (user.IsVerified)
                    return new AuthResponse
                    {
                        User = new UserDTO
                        {
                            UserId = user.UserId,
                            Name = user.Name,
                            EmailOrPhone = user.EmailOrPhone,
                            Role = user.Role,
                            IsVerified = true,
                            CreatedAt = user.CreatedAt,
                            CompanyId = null
                        },
                        Message = "User already verified.",
                        SubscriptionActive = subscriptionActive,
                        SubscriptionMessage = subscriptionMessage
                    };

                // 5️⃣ Mark user as verified
                user.IsVerified = true;
                await _userRepo.UpdateUserAsync(user);
                await GrantAllPermissionsForUserAsync(user.UserId, user.CompanyId ?? 0);

                // 6️⃣ Generate JWT with null CompanyId
                var userForToken = new User
                {
                    UserId = user.UserId,
                    Name = user.Name,
                    EmailOrPhone = user.EmailOrPhone,
                    Role = user.Role,
                    IsVerified = true,
                    CreatedAt = user.CreatedAt,
                    CompanyId = null
                };
                var token = _tokenHelper.GenerateJwt(userForToken);
                var refreshToken = await _tokenManager.GenerateAndSaveRefreshToken(user.UserId);

                // 7️⃣ Return full response
                return new AuthResponse
                {
                    User = new UserDTO
                    {
                        UserId = user.UserId,
                        Name = user.Name,
                        EmailOrPhone = user.EmailOrPhone,
                        Role = user.Role,
                        IsVerified = true,
                        CreatedAt = user.CreatedAt,
                        CompanyId = null
                    },
                    Token = token,
                    RefreshToken = refreshToken.Token,
                    Message = "OTP verified and user activated.",
                    SubscriptionActive = subscriptionActive,
                    SubscriptionMessage = subscriptionMessage
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying OTP for {EmailOrPhone}", request.EmailOrPhone);

                return new AuthResponse
                {
                    User = null,
                    Token = null,
                    RefreshToken = null,
                    Message = $"OTP verification failed: {ex.Message}",
                    SubscriptionActive = false,
                    SubscriptionMessage = "Unable to verify subscription."
                };
            }
        }


        public async Task<BaseResponseWithResetToken> VerifyResetOtpAndGetTokenAsync(OtpVerifyRequest request)
        {
            request.EmailOrPhone = NormalizePhone(request.EmailOrPhone);
            var isPhone = Regex.IsMatch(request.EmailOrPhone, PhoneWithCountryCodePattern);

            bool isValid = isPhone
                ? await _smsService.VerifyOtpAsync(request.EmailOrPhone, request.Otp)
                : await _otpRepo.ValidateOtpAsync(request.EmailOrPhone, request.Otp);

            if (!isValid)
                throw new Exception("Invalid or expired OTP.");

            if (!isPhone)
                await _otpRepo.MarkOtpUsedAsync(request.EmailOrPhone, request.Otp);

            var user = await _userRepo.GetByEmailOrPhoneAsync(request.EmailOrPhone)
                ?? throw new Exception("User not found.");

            var rawToken = Guid.NewGuid().ToString();
            var token = new PasswordResetToken
            {
                UserId = user.UserId,
                Token = rawToken,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMinutes(10)
            };

            await _userRepo.SavePasswordResetTokenAsync(token);

            return new BaseResponseWithResetToken
            {
                Message = "OTP verified. Use resetToken to reset your password.",
                ResetToken = rawToken
            };
        }

        public async Task<BaseResponse> ResetPasswordWithTokenAsync(ResetWithTokenRequest request)
        {
            var tokenEntity = await _userRepo.GetValidPasswordResetTokenAsync(request.ResetToken)
                ?? throw new Exception("Invalid or expired reset token.");

            var hash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            await _userRepo.UpdatePasswordAsync(tokenEntity.User.EmailOrPhone, hash);
            await _userRepo.MarkPasswordResetTokenAsUsedAsync(tokenEntity.Id);

            return new BaseResponse { Message = "Password reset successful." };
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            try
            {
                request.EmailOrPhone = NormalizePhone(request.EmailOrPhone);

                var user = await _userRepo.GetByEmailOrPhoneAsync(request.EmailOrPhone);
                if (user == null)
                    throw new UserLoginException("User not found.");

                if (!user.IsVerified)
                    throw new UserLoginException("Account not verified.");

                var validPassword = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
                if (!validPassword)
                    throw new UserLoginException("Invalid password.");

                // --------------------------------------------
                // 🔥 Subscription + Trial Check (NO THROW!)
                // --------------------------------------------
                bool isActive = false;
                string subMsg = "";

                var subscription = await _subscriptionRepo.GetActiveSubscriptionByUserIdAsync(user.UserId);
                var trial = await _subscriptionRepo.GetTrialByUserIdAsync(user.UserId);

                if (subscription != null)
                {
                    isActive = true;
                    subMsg = "Active subscription.";
                }
                else if (trial != null && DateTime.UtcNow <= trial.TrialEnd)
                {
                    isActive = true;
                    subMsg = "Trial active.";
                }
                else
                {
                    isActive = false;
                    subMsg = "No active subscription. Trial expired.";
                }

                var token = _tokenHelper.GenerateJwt(user);
                var refreshToken = await _tokenManager.GenerateAndSaveRefreshToken(user.UserId);

                return new AuthResponse
                {
                    User = new UserDTO
                    {
                        UserId = user.UserId,
                        Name = user.Name,
                        EmailOrPhone = user.EmailOrPhone,
                        Role = user.Role,
                        IsVerified = true,
                        CreatedAt = user.CreatedAt
                    },
                    Token = token,
                    RefreshToken = refreshToken.Token,
                    Message = "Login successful.",
                    SubscriptionActive = isActive,
                    SubscriptionMessage = subMsg
                };
            }
            catch (UserLoginException)
            {
                throw; // rethrow custom exception for controller to handle
            }
            catch (Exception ex)
            {
                // fallback for unexpected errors
                throw new UserLoginException("An error occurred during login. Please try again.", ex);
            }
        }
        public async Task<UserWithTrialDTO?> GetUserByIdAsync(int userId)
        {
            var user = await _userRepo.GetByIdAsync(userId);
            if (user == null) return null;

            var trial = await _subscriptionRepo.GetTrialByUserIdAsync(userId);
            var activeSub = await _subscriptionRepo.GetActiveSubscriptionByUserIdAsync(userId);

            return new UserWithTrialDTO
            {
                UserId = user.UserId,
                Name = user.Name,
                EmailOrPhone = user.EmailOrPhone,
                Role = user.Role,
                IsVerified = user.IsVerified,
                CreatedAt = user.CreatedAt,
                ProfileImageUrl = user.ImageUrl,
                CompanyId = user.CompanyId,
                TrialStart = trial?.TrialStart,
                TrialEnd = trial?.TrialEnd,
                HasActiveSubscription = activeSub != null && activeSub.IsActive
            };
        }
        public async Task<BaseResponse> SendOtpForLoginAsync(string emailOrPhone)
        {
            emailOrPhone = NormalizePhone(emailOrPhone);

            var user = await _userRepo.GetByEmailOrPhoneAsync(emailOrPhone)
                ?? throw new Exception("User not found.");
            if (!user.IsVerified)
                throw new Exception("User is not verified.");

            var otp = new Random().Next(1000, 9999).ToString();
            await _otpRepo.SaveOtpAsync(emailOrPhone, otp);

            if (Regex.IsMatch(emailOrPhone, PhoneWithCountryCodePattern))
                await _smsService.SendSmsAsync(emailOrPhone);
            else
                await _emailService.SendEmailAsync(
                    emailOrPhone,
                    "Login OTP",
                    $"<p>🔑 Your login OTP is: <strong>{otp}</strong></p>"
                );

            return new BaseResponse { Message = "OTP sent for login." };
        }

        public async Task<AuthResponse> LoginWithOtpAsync(OtpLoginRequest request)
        {
            request.EmailOrPhone = NormalizePhone(request.EmailOrPhone);

            bool isPhone = Regex.IsMatch(request.EmailOrPhone, PhoneWithCountryCodePattern);
            bool otpIsValid = isPhone
                ? await _smsService.VerifyOtpAsync(request.EmailOrPhone, request.Otp)
                : await _otpRepo.ValidateOtpAsync(request.EmailOrPhone, request.Otp);

            if (!otpIsValid)
                throw new Exception("Invalid or expired OTP.");

            if (!isPhone)
                await _otpRepo.MarkOtpUsedAsync(request.EmailOrPhone, request.Otp);

            var user = await _userRepo.GetByEmailOrPhoneAsync(request.EmailOrPhone)
                ?? throw new Exception("User not found.");

            var token = _tokenHelper.GenerateJwt(user);
            var refreshToken = await _tokenManager.GenerateAndSaveRefreshToken(user.UserId);

            return new AuthResponse
            {
                User = new UserDTO
                {
                    UserId = user.UserId,
                    Name = user.Name,
                    EmailOrPhone = user.EmailOrPhone,
                    Role = user.Role,
                    IsVerified = user.IsVerified,
                    CreatedAt = user.CreatedAt
                },
                Token = token,
                RefreshToken = refreshToken.Token,
                Message = "Login via OTP successful."
            };
        }

        public async Task<AuthResponse> RefreshAccessTokenAsync(string oldRefreshToken)
        {
            var allTokens = await _userRepo.GetAllActiveRefreshTokensAsync();
            var tokenEntity = allTokens.FirstOrDefault(t =>
                !t.IsRevoked &&
                t.ExpiresAt > DateTime.UtcNow &&
                BCrypt.Net.BCrypt.Verify(oldRefreshToken, t.Token)
            );

            if (tokenEntity == null)
                throw new Exception("Invalid or expired refresh token.");

            var user = tokenEntity.User ?? throw new Exception("User not found.");

            tokenEntity.IsRevoked = true;
            await _userRepo.RevokeRefreshTokenAsync(tokenEntity);

            var refreshToken = await _tokenManager.GenerateAndSaveRefreshToken(user.UserId);
            var newAccessToken = _tokenHelper.GenerateJwt(user);

            return new AuthResponse
            {
                User = new UserDTO
                {
                    UserId = user.UserId,
                    Name = user.Name,
                    EmailOrPhone = user.EmailOrPhone,
                    Role = user.Role,
                    IsVerified = user.IsVerified,
                    CreatedAt = user.CreatedAt

                },
                Token = newAccessToken,
                RefreshToken = refreshToken.Token,
                Message = "Access token refreshed successfully with new refresh token."
            };
        }

        public async Task<BaseResponse> LogoutAsync(string refreshToken)
        {
            var allTokens = await _userRepo.GetAllActiveRefreshTokensAsync();
            var tokenEntity = allTokens.FirstOrDefault(t =>
                !t.IsRevoked &&
                t.ExpiresAt > DateTime.UtcNow &&
                BCrypt.Net.BCrypt.Verify(refreshToken, t.Token)
            );

            if (tokenEntity == null)
                throw new Exception("Invalid or expired refresh token.");

            if (tokenEntity.IsRevoked)
                return new BaseResponse { Message = "Token already revoked." };

            await _userRepo.RevokeRefreshTokenAsync(tokenEntity);
            return new BaseResponse { Message = "Logout successful." };
        }

        public async Task<BaseResponse> UpdateProfileAsync(UpdateProfileRequest request)
        {
            var user = await _userRepo.GetByIdAsync(request.UserId)
                ?? throw new Exception("User not found.");

            user.Name = request.Name;

            if (request.ImageStream != null && !string.IsNullOrEmpty(request.FileName))
            {
                string imageUrl = await _cloudinaryService.UploadImageAsync(request.ImageStream, request.FileName);
                user.ImageUrl = imageUrl;
            }

            await _userRepo.UpdateUserAsync(user);
            return new BaseResponse { Message = "Profile updated successfully." };
        }

        private async Task<RefreshToken> GenerateAndSaveRefreshToken(int userId)
        {
            var rawToken = Guid.NewGuid().ToString();
            var hashedToken = BCrypt.Net.BCrypt.HashPassword(rawToken);

            var token = new RefreshToken
            {
                Token = hashedToken,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                UserId = userId
            };

            await _userRepo.SaveRefreshTokenAsync(token);
            return new RefreshToken { Token = rawToken };
        }

        private string NormalizePhone(string input)
        {
            if (Regex.IsMatch(input, PhonePattern))
                return $"+91{input}";
            return input;
        }
        public async Task<BaseResponse> ResendOtpAsync(string emailOrPhone, string? purpose)
        {
            emailOrPhone = NormalizePhone(emailOrPhone);

            var user = await _userRepo.GetByEmailOrPhoneAsync(emailOrPhone)
                ?? throw new Exception("User not found.");

            var otp = new Random().Next(1000, 9999).ToString();
            await _otpRepo.SaveOtpAsync(emailOrPhone, otp);

            if (Regex.IsMatch(emailOrPhone, PhoneWithCountryCodePattern))
            {
                await _smsService.SendSmsAsync(emailOrPhone);
            }
            else
            {
                var subject = $"{(purpose ?? "Verification")} OTP";
                var html = $"<p>🔁 Your OTP is: <strong>{otp}</strong></p>";
                await _emailService.SendEmailAsync(emailOrPhone, subject, html);
            }

            return new BaseResponse { Message = "OTP resent successfully." };
        }

        public async Task<BaseResponse> SetupEmployeePasswordAsync(SetupPasswordRequest request)
        {
            Console.WriteLine("🔹 [Service] SetupEmployeePasswordAsync() STARTED");

            // Step 1: Validate inputs
            if (string.IsNullOrEmpty(request.Token) || string.IsNullOrEmpty(request.NewPassword))
            {
                Console.WriteLine("❌ Missing token or password.");
                throw new Exception("Token and password are required.");
            }

            // Step 2: Decrypt token
            string decryptedJson;
            try
            {
                Console.WriteLine($"🔹 Decrypting token: {request.Token}");
                decryptedJson = AesEncryptionHelper.DecryptQueryString(request.Token);
                Console.WriteLine($"✅ Token decrypted: {decryptedJson}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Token decryption failed: {ex.Message}");
                throw new Exception("Invalid token.");
            }

            // Step 3: Deserialize payload
            SetupPasswordPayload? payload;
            try
            {
                payload = JsonSerializer.Deserialize<SetupPasswordPayload>(decryptedJson);
                if (payload == null)
                    throw new Exception("Payload is null after deserialization.");

                Console.WriteLine($"✅ Payload parsed: EmployeeId={payload.EmployeeId}, Expiry={payload.Expiry}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Payload parsing failed: {ex.Message}");
                throw new Exception("Failed to parse token.");
            }

            // Step 4: Check expiry
            if (payload.Expiry < DateTime.UtcNow)
            {
                Console.WriteLine($"❌ Token expired at {payload.Expiry}, now={DateTime.UtcNow}");
                throw new Exception("Setup link has expired.");
            }

            // Step 5: Hash password
            try
            {
                Console.WriteLine("🔹 Hashing password...");
                var hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);

                // Step 6: Save to DB
                Console.WriteLine($"🔹 Saving password for EmployeeId={payload.EmployeeId}...");
                await _userRepo.SavePasswordAsync(payload.EmployeeId, hashedPassword);
                Console.WriteLine("✅ Password saved successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Failed to save password: {ex.Message}");
                throw;
            }

            Console.WriteLine("✅ [Service] SetupEmployeePasswordAsync() COMPLETED");
            return new BaseResponse { Message = "Password set successfully." };
        }
        public async Task<EmployeeLoginResponse?> EmployeeLoginAsync(EmployeeLoginRequest request)
        {
            var employee = await _userRepo.GetByEmailAsync(request.Email);

            if (employee == null)
                return null;

            if (!BCrypt.Net.BCrypt.Verify(request.Password, employee.PasswordHash))
                return null;

            // ✅ get the EmployeeLogin row for this employee
            var employeeLogin = await _userRepo.GetEmployeeLoginByEmployeeIdAsync(employee.EmployeeId);
            if (employeeLogin == null)
            {
                employeeLogin = await _userRepo.CreateEmployeeLoginAsync(new EmployeeLogin
                {
                    EmployeeId = employee.EmployeeId,
                    FullName = employee.FullName,
                    Email = employee.Email,
                    PasswordHash = employee.PasswordHash,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    CompanyId = employee.CompanyId
                });
            }

            // ✅ Grab client IP from HttpContext
            var ipAddress = _httpContext.HttpContext?.Connection?.RemoteIpAddress?.ToString();

            // ✅ Get latitude/longitude using helper
            var (lat, lon) = await _geoService.GetLocationFromIp(ipAddress);

            // ✅ Save login location with EmployeeLoginId
            var loginLocation = new EmployeeLoginLocation
            {
                EmployeeLoginId = employeeLogin.Id,
                Latitude = lat,
                Longitude = lon,
                CreatedAt = DateTime.UtcNow
            };

            await _userRepo.SaveEmployeeLoginLocationAsync(loginLocation);

            // ✅ Generate token with coordinates included
            return new EmployeeLoginResponse
            {
                EmployeeId = employee.EmployeeId,
                FullName = employee.FullName,
                Email = employee.Email,
                Token = _tokenHelper.GenerateEmployeeJwt(
                    employee.EmployeeId,
                    employee.FullName,
                    employee.Email,
                    employee.CompanyId,
                    lat,
                    lon
                ),
                Message = "Login successful.",
                Latitude = lat,
                Longitude = lon
            };
        }

        public async Task<EmployeeLogin?> GetByWorkEmailAsync(string workEmail)
        {
            return await _userRepo.GetByWorkEmailAsync(workEmail);
        }


        public async Task<IEnumerable<UserDTO>> GetAllUsersAsync()
        {
            int companyId = GetCurrentCompanyId();
            var users = await _userRepo.GetAllUsersAsync(companyId); 
            return users.Select(u => new UserDTO
            {
                UserId = u.UserId,
                Name = u.Name,
                EmailOrPhone = u.EmailOrPhone,
                Role = u.Role,
                IsVerified = u.IsVerified,
                CreatedAt = u.CreatedAt,
                ProfileImageUrl = u.ImageUrl, // optional
                CompanyId = u.CompanyId       // make sure this field exists in your DB model
            });
        }


        private async Task GrantAllPermissionsForUserAsync(int userId, int companyId)
        {
            if (companyId == null || companyId == 0)
                return; // skip until company is created
            // 1. Get all modules of the company
            var modules = await _moduleRepo.GetAllAsync(companyId);

            // 2. For each module, insert a Permission record with full access
            foreach (var module in modules)
            {
                var permission = new Permission
                {
                    AdminUserId = userId,
                    ModuleId = module.ModuleId,
                    CanView = true,
                    CanCreate = true,
                    CanEdit = true,
                    CanDelete = true,
                    CreatedAt = DateTime.UtcNow
                };

                await _permissionRepo.CreateAsync(permission);
            }
        }


        public async Task<UserWithEmployeesDTO?> GetAllEmployeesByUserIdAsync(int userId)
        {
            var jsonResult = await _userRepo.GetAllEmployeeByUserId(userId);

            if (string.IsNullOrWhiteSpace(jsonResult) || jsonResult == "{}")
                return null;

            try
            {
                using var doc = JsonDocument.Parse(jsonResult);
                var root = doc.RootElement;

                var userDto = new UserWithEmployeesDTO
                {
                    UserId = root.GetProperty("UserId").GetInt32(),
                    UserName = root.GetProperty("UserName").GetString() ?? string.Empty,
                    Employees = new List<EmployeeDTO>()
                };

                if (root.TryGetProperty("Employees", out var employeesJson) && employeesJson.ValueKind == JsonValueKind.Array)
                {
                    foreach (var empJson in employeesJson.EnumerateArray())
                    {
                        userDto.Employees.Add(new EmployeeDTO
                        {
                            EmployeeId = empJson.GetProperty("EmployeeId").GetInt32(),
                            EmployeeName = empJson.GetProperty("EmployeeName").GetString() ?? string.Empty
                        });
                    }
                }

                return userDto;
            }
            catch
            {
                return null; // optional: log error
            }
        }


        // Simple fix: close objects/arrays if truncated
        private string AutoFixJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return "{}";

            json = json.Trim();

            // Ensure root object starts with { and ends with }
            if (!json.StartsWith("{")) json = "{" + json;
            if (!json.EndsWith("}")) json = json + "}";

            // Ensure Employees array exists and is closed
            int empIndex = json.IndexOf("\"Employees\":");
            if (empIndex >= 0)
            {
                int arrStart = json.IndexOf("[", empIndex);
                int arrEnd = json.LastIndexOf("]", empIndex);
                if (arrStart >= 0 && arrEnd < arrStart)
                    json += "]"; // close array if missing
            }

            return json;
        }
        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");

            if (companyId.Value <= 0)
                throw new UnauthorizedAccessException("Invalid company ID in context");

            return companyId.Value;
        }






        public async Task<List<EmployeeByCompany>> GetAllEmployeeByCompanyIdAsync()
        {
            try
            {
                // 1️⃣ Get current company ID
                int companyId = GetCurrentCompanyId();
                if (companyId <= 0)
                    throw new ArgumentException("Invalid company ID.");

                // 2️⃣ Call DAL method
                var employees = await _userRepo.GetAllEmployeeByCompanyIdAsync(companyId);

                if (employees == null || !employees.Any())
                    return new List<EmployeeByCompany>(); // return empty list if none found

                // 3️⃣ Map DAL Employee -> BLL EmployeeResponse
                var employeeResponses = employees.Select(e => new EmployeeByCompany
                {
                    Id = e.Id,
                    EmployeeCode = e.EmployeeCode,
                    FullName = e.FullName,
                    WorkEmail = e.WorkEmail,
                   
                }).ToList();

                return employeeResponses;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching employees: {ex.Message}");
                throw; // rethrow to be handled by controller
            }
        }
    }
}
