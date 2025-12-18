using HIT.DAL.Models;
using HIT.DAL.Models.EmployeeEntity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces
{
    public interface IUserRepository
    {
        Task<UserTrial> UpdateUserTrialAsync(int userId, int subscriptionId, DateTime paymentDate);
        Task<User?> GetByEmailOrPhoneAsync(string contact);
        Task<User> CreateUserAsyncw(User user);
        Task<User> CreateUserAsync(User user);
        Task UpdateVerificationAsync(string contact);
        Task UpdatePasswordAsync(string emailOrPhone, string newPasswordHash);
        Task SaveRefreshTokenAsync(RefreshToken token);
        Task<RefreshToken?> GetRefreshTokenAsync(string token);
        Task<List<RefreshToken>> GetAllActiveRefreshTokensAsync();
        Task RevokeRefreshTokenAsync(RefreshToken token);

        Task SaveTrialAsync(UserTrial trial);
        Task<UserTrial?> GetTrialByUserIdAsync(int userId);

        Task<User?> GetByIdAsync(int userId);
        Task UpdateUserAsync(User user);
        Task SavePasswordResetTokenAsync(PasswordResetToken token);
        Task<PasswordResetToken?> GetValidPasswordResetTokenAsync(string resetToken);
        Task<bool> MarkPasswordResetTokenAsUsedAsync(int tokenId); // ✅ Updated signature

        Task<EmployeeLogin?> GetByEmployeeIdAsync(int employeeId);
        Task<EmployeeLogin?>GetByEmailAsync(string email);
        Task<bool> SavePasswordAsync(int employeeId, string HashedPassword);
        Task<string> GetEmployeeNameByIdAsync(int employeeId);
        Task<Employee> GetEmployeeByWorkEmailAsync(string workEmail);
        Task<EmployeeLogin?> GetLoginWithEmployeeInfoAsync(string workEmail);
        Task<EmployeeLogin?> GetByWorkEmailAsync(string workEmail);
       // Task<User> CreateUserWithRolesAsync(User user);

        Task<IEnumerable<User>> GetAllUsersAsync(int companyId);

        Task<string> GetAllEmployeeByUserId(int userId);
        Task<EmployeeLogin?> GetEmployeeLoginAsync(int employeeId);

        Task<int> SaveEmployeeLoginLocationAsync(EmployeeLoginLocation location);
        Task<EmployeeLoginLocation?> GetLatestLoginLocationAsync(int employeeLoginId);
        Task<EmployeeLogin?> GetEmployeeLoginByEmployeeIdAsync(int employeeId);
        Task<EmployeeLogin> CreateEmployeeLoginAsync(EmployeeLogin login);
        Task<List<Employee>> GetAllEmployeeByCompanyIdAsync(int companyId);





    }
}
