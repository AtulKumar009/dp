using HIT.API.Models;
using HIT.BLL.Exceptions;
using HIT.BLL.Interfaces;
using HIT.BLL.Services;
using HIT.Common.DTOs;
using HIT.Common.DTOs.Auth;
using HIT.Common.DTOs.Employee;
using HIT.Common.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace HIT.API.Controllers
{
    [ApiController]
    [Route("api/user-auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService , ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("signup")]
        [ProducesResponseType(typeof(SignupResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Signup([FromBody] SignupRequest request)
        {
            var result = await _authService.SignupAsync(request);
            return Ok(result);
        }

        [HttpPost("verify-otp")]
        [ProducesResponseType(typeof(AuthResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> VerifyOtp([FromBody][Required] OtpVerifyRequest request)
        {
            var result = await _authService.VerifyOtpAsync(request);
            return Ok(result);
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(AuthResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Login([FromBody][Required] LoginRequest request)
        {
            try
            {
                var result = await _authService.LoginAsync(request);
                return Ok(new
                {
                    success = true,
                    message = result.Message,
                    data = result,
                    subscriptionActive = result.SubscriptionActive,
                    subscriptionMessage = result.SubscriptionMessage
                });
            }
            catch (UserLoginException ex)
            {
                _logger.LogWarning(ex, "Login failed for {EmailOrPhone}", request.EmailOrPhone);
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during login for {EmailOrPhone}", request.EmailOrPhone);
                return StatusCode(500, new
                {
                    success = false,
                    message = "An unexpected error occurred. Please try again."
                });
            }
        }


        [HttpPost("send-login-otp")]
        [ProducesResponseType(typeof(BaseResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> SendOtpForLogin([FromBody][Required] LoginOtpRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.EmailOrPhone))
                return BadRequest(new { message = "Email or Phone is required." });

            var response = await _authService.SendOtpForLoginAsync(request.EmailOrPhone);
            return Ok(response);
        }

        [HttpPost("login-with-otp")]
        [ProducesResponseType(typeof(AuthResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> LoginWithOtp([FromBody][Required] OtpLoginRequest request)
        {
            var response = await _authService.LoginWithOtpAsync(request);
            return Ok(response);
        }

        [HttpPost("forgot-password")]
        [ProducesResponseType(typeof(BaseResponse), 200)]
        [ProducesResponseType(typeof(BaseResponse), 400)]
        public async Task<IActionResult> ForgotPassword([FromBody][Required] ForgotPasswordRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.EmailOrPhone))
                return BadRequest(new BaseResponse { Message = "Please provide a valid email or phone number." });

            try
            {
                var response = await _authService.ForgotPasswordAsync(request);
                return Ok(response);
            }
            catch (UserNotFoundException ex)
            {
                // Custom user-friendly exception
                return BadRequest(new BaseResponse { Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new BaseResponse { Message = $"Operation failed: {ex.Message}" });
            }
            catch (Exception ex)
            {
                // Log the actual exception for debugging
                Console.WriteLine($"[ForgotPassword Error]: {ex}");
                return BadRequest(new BaseResponse { Message = "Something went wrong. Please try again later." });
            }
        }
[HttpPost("verify-reset-otp")]
[ProducesResponseType(typeof(BaseResponseWithResetToken), 200)]
[ProducesResponseType(400)]
public async Task<IActionResult> VerifyResetOtp([FromBody][Required] OtpVerifyRequest request)
{
    try
    {
        var result = await _authService.VerifyResetOtpAndGetTokenAsync(request);
        return Ok(result);
    }
    catch (Exception ex)
    {
        // Log exception
        _logger.LogError(ex, "Error verifying OTP for {EmailOrPhone}", request.EmailOrPhone);

        // Return user-friendly response instead of 500
        var response = new BaseResponseWithResetToken
        {
            Message = ex.Message ?? "Failed to verify OTP.",
           
        };

        return BadRequest(response); // 400 instead of 500
    }
}

        [HttpPost("reset-password-with-token")]
        [ProducesResponseType(typeof(BaseResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> ResetPasswordWithToken([FromBody][Required] ResetWithTokenRequest request)
        {
            var response = await _authService.ResetPasswordWithTokenAsync(request);
            return Ok(response);
        }

        [HttpPost("refresh-token")]
        [ProducesResponseType(typeof(AuthResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> RefreshToken([FromBody][Required] RefreshTokenRequest request)
        {
            var result = await _authService.RefreshAccessTokenAsync(request.RefreshToken);
            return Ok(result);
        }

        [HttpPost("logout")]
        [ProducesResponseType(typeof(BaseResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Logout([FromBody][Required] LogoutRequest request)
        {
            var response = await _authService.LogoutAsync(request.RefreshToken);
            return Ok(response);
        }
        [HttpPost("superadmin-create-user")]
        [Authorize(Roles = "SuperAdmin")]
        [ProducesResponseType(typeof(UserLoginResponse), 200)]
        public async Task<IActionResult> SuperAdminCreateUser([FromBody] SuperAdminCreateUserRequest request)
        {
            var response = await _authService.SuperAdminCreateUserAsync(request);
            return Ok(response);
        }


        [HttpPost("update-profile")]
        [ProducesResponseType(typeof(BaseResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> UpdateProfile([FromForm] UpdateProfileFormRequest formRequest)
        {
            var request = new UpdateProfileRequest
            {
                UserId = formRequest.UserId,
                Name = formRequest.Name,
                ImageStream = formRequest.Image?.OpenReadStream(),
                FileName = formRequest.Image?.FileName
            };

            var result = await _authService.UpdateProfileAsync(request);
            return Ok(result);
        }

        [HttpPost("resend-otp")]
        [ProducesResponseType(typeof(BaseResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> ResendOtp([FromBody][Required] ResendOtpRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.EmailOrPhone))
                return BadRequest(new { message = "Email or Phone is required." });

            var response = await _authService.ResendOtpAsync(request.EmailOrPhone, request.Purpose);
            return Ok(response);
        }

        [HttpPost("employee-setup-password")]
        public async Task<IActionResult> SetupPassword([FromBody] SetupPasswordRequest request)
        {
            try
            {
                Console.WriteLine("🔧 [POST] /employee-auth/setup-password HIT");
                var response = await _authService.SetupEmployeePasswordAsync(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Setup Error: {ex.Message}");
                return StatusCode(500, new { message = ex.Message });
            }
        }
        [HttpPost("employee-authenaticqtio")]
        public async Task<IActionResult> EmployeeLogin([FromBody] EmployeeLoginRequest request)
        {
            Console.WriteLine("🔧 EmployeeLogin HIT");
            Console.WriteLine($"Email: {request?.Email ?? "NULL"}");
            Console.WriteLine($"Password: {request?.Password ?? "NULL"}");

            if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
                return BadRequest(new { message = "Email or Password is required." });

            var response = await _authService.EmployeeLoginAsync(request);

            if (response == null)
                return BadRequest(new { message = "Invalid credentials." });

            return Ok(response);
        }
        [HttpPost("employee-login-raw")]
        [ApiExplorerSettings(IgnoreApi = true)]
        [AllowAnonymous]
        public async Task<IActionResult> EmployeeLoginRaw()
        {
            // disable the default body model validation
            Request.EnableBuffering();

            using var reader = new StreamReader(Request.Body, leaveOpen: true);
            var body = await reader.ReadToEndAsync();

            Console.WriteLine("🚀 HIT employee-login-raw!");
            Console.WriteLine("💬 RAW BODY: " + body);

            // Reset stream position in case something else reads it later
            Request.Body.Position = 0;

            return Ok(new { raw = body });
        }
        /// <summary>
        /// Get all registered users
        /// </summary>
        [HttpGet("all")]
        [ProducesResponseType(typeof(IEnumerable<UserDTO>), 200)]
        [ProducesResponseType(400)]
        [Authorize] // Optional: require auth
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var users = await _authService.GetAllUsersAsync();
                return Ok(users);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get all employees under a specific user
        /// </summary>
        [HttpGet("User-Employee/{userId}")]
        [ProducesResponseType(typeof(UserWithEmployeesDTO), 200)]
        [ProducesResponseType(404)]
        [Authorize] // optional, require login
        public async Task<IActionResult> GetAllEmployeesByUserId([FromRoute] int userId)
        {
            try
            {
                var userWithEmployees = await _authService.GetAllEmployeesByUserIdAsync(userId);
                if (userWithEmployees == null)
                    return NotFound(new { message = $"No user found with UserId={userId}" });

                return Ok(userWithEmployees);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("getEmployee/companyId/{companyId}")]
        public async Task<IActionResult> GetAllEmployeeByCompanyId([FromRoute] int companyId)
        {
            try
            {
                // 1️⃣ Validate input
                if (companyId <= 0)
                {
                    return BadRequest(new
                    {
                        status = 400,
                        message = "Invalid company ID."
                    });
                }

                // 2️⃣ Call BLL/service method
                var employees = await _authService.GetAllEmployeeByCompanyIdAsync();

                // 3️⃣ Check if result is empty
                if (employees == null )
                {
                    return NotFound(new
                    {
                        status = 404,
                        message = "No employees found for this company."
                    });
                }

                // 4️⃣ Return OK response
                return Ok(new
                {
                    status = 200,
                    message = "Employees retrieved successfully.",
                    data = employees
                });
            }
            catch (Exception ex)
            {
                // 5️⃣ Handle unexpected errors
                return StatusCode(500, new
                {
                    status = 500,
                    message = "An error occurred while fetching employees.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        [HttpPost("add-user-from-employee")]
        [Authorize(Roles = "SuperAdmin")]
        [ProducesResponseType(typeof(CreateUserFromEmployeeResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> AddUserFromEmployee([FromBody] CreateUserFromEmployeeRequest request)
        {
            _logger.LogInformation("🔥 AddUserFromEmployee hit | EmployeeId={EmployeeId}", request?.EmployeeId);

            if (request == null || request.EmployeeId <= 0 )
            {
                _logger.LogWarning("⚠️ Invalid request payload for AddUserFromEmployee.");
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid request data. EmployeeId and Password are required."
                });
            }

            try
            {
                var response = await _authService.AddUserFromEmployeeAsync(request);

                if (response == null)
                {
                    _logger.LogWarning("❌ AddUserFromEmployeeAsync returned null for EmployeeId={EmployeeId}",
                        request.EmployeeId);

                    return BadRequest(new
                    {
                        success = false,
                        message = "Failed to create user from employee. Service returned no data."
                    });
                }

                _logger.LogInformation("✅ User successfully created from employee. EmployeeId={EmployeeId}",
                    request.EmployeeId);

                return Ok(new
                {
                    success = true,
                    message = "User successfully created from employee!",
                    data = response
                });
            }
            catch (UserNotFoundException ex)
            {
                _logger.LogWarning(ex, "❌ Employee not found for EmployeeId={EmployeeId}", request.EmployeeId);

                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "⚠️ Business rule failed for EmployeeId={EmployeeId}", request.EmployeeId);

                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "💀 Unexpected error in AddUserFromEmployee | EmployeeId={EmployeeId}",
                    request.EmployeeId);

                return StatusCode(500, new
                {
                    success = false,
                    message = "Something went sideways while creating user from employee.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }
    }
}
