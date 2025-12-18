using HIT.Common.DTOs;
using HIT.Common.DTOs.Auth;
using HIT.Common.DTOs.Employee;
using HIT.DAL.Models;
using HIT.DAL.Models.EmployeeEntity;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces
{
    public interface IAuthService
    {
        Task<SignupResponse> SignupAsync(SignupRequest request);
        Task<CreateUserFromEmployeeResponse> AddUserFromEmployeeAsync(CreateUserFromEmployeeRequest request);
        Task<AuthResponse> VerifyOtpAsync(OtpVerifyRequest request); // still needed for signup flow
        Task<BaseResponse> ForgotPasswordAsync(ForgotPasswordRequest request);
        Task<UserLoginResponse> SuperAdminCreateUserAsync(SuperAdminCreateUserRequest request);

        // ✅ NEW FLOW: OTP verified once → reset token generated → used to reset password
        Task<BaseResponseWithResetToken> VerifyResetOtpAndGetTokenAsync(OtpVerifyRequest request);
        Task<BaseResponse> ResetPasswordWithTokenAsync(ResetWithTokenRequest request);

        Task<AuthResponse> LoginAsync(LoginRequest request);
        Task<BaseResponse> SendOtpForLoginAsync(string emailOrPhone);
        Task<AuthResponse> LoginWithOtpAsync(OtpLoginRequest request);

        Task<AuthResponse> RefreshAccessTokenAsync(string refreshToken);
        Task<BaseResponse> LogoutAsync(string refreshToken);

        Task<BaseResponse> UpdateProfileAsync(UpdateProfileRequest request);

        Task<BaseResponse> ResendOtpAsync(string emailOrPhone, string? purpose);

        Task<BaseResponse> SetupEmployeePasswordAsync(SetupPasswordRequest request);
        Task<EmployeeLoginResponse> EmployeeLoginAsync(EmployeeLoginRequest request);
        Task<EmployeeLogin?> GetByWorkEmailAsync(string workEmail);
        Task<IEnumerable<UserDTO>> GetAllUsersAsync();
        Task<UserWithEmployeesDTO?> GetAllEmployeesByUserIdAsync(int userId);


        Task<List<EmployeeByCompany>> GetAllEmployeeByCompanyIdAsync();
        Task<UserWithTrialDTO?> GetUserByIdAsync(int userId);



    }
}
