using Dapper;
using DocumentFormat.OpenXml.Math;
using HIT.DAL.db;
using HIT.DAL.Interfaces;
using HIT.DAL.Models;
using HIT.DAL.Models.EmployeeEntity;
using HIT.DAL.Models.Subscription;
using Microsoft.Data.SqlClient;

using Microsoft.Data.SqlTypes; 
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;


namespace HIT.DAL.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;
        private readonly AppDbContext _context; // 🔄 Updated
        private readonly ILogger<UserRepository> _logger; // For logging    

        public UserRepository(IConfiguration config, AppDbContext context,ILogger<UserRepository> logger) // 🔄 Updated
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
            _context = context;
            _logger = logger;
        }

        public async Task<User?> GetByEmailOrPhoneAsync(string emailOrPhone)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                using var cmd = new SqlCommand("usp_GetUserByEmailOrPhone", conn)
                {
                    CommandTimeout = 30,
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("@EmailOrPhone", SqlDbType.NVarChar, 100).Value = emailOrPhone;

                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return new User
                    {
                        UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        EmailOrPhone = reader.GetString(reader.GetOrdinal("EmailOrPhone")),
                        PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                        Role = reader.GetString(reader.GetOrdinal("Role")),
                        IsVerified = reader.GetBoolean(reader.GetOrdinal("IsVerified")),
                        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                        CompanyId = reader.IsDBNull(reader.GetOrdinal("CompanyId"))? null : reader.GetInt32(reader.GetOrdinal("CompanyId"))
                    };
                }
                return null;
            }
            catch (SqlException ex)
            {
                // Log and rethrow or handle gracefully
                Console.WriteLine($"SQL Error: {ex.Message}");
                throw; // Or return null if you want to suppress it
            }
            catch (Exception ex)
            {
                // Handle non-SQL errors
                Console.WriteLine($"General Error: {ex.Message}");
                throw;
            }
        }
       

        public async Task<User> CreateUserAsyncw(User user)
        {
            var query = @"
            INSERT INTO Users (Name, EmailOrPhone, PasswordHash, Role, IsVerified, CreatedAt, CompanyId)
            VALUES (@Name, @EmailOrPhone, @PasswordHash, @Role, @IsVerified, @CreatedAt, @CompanyId);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", user.Name);
                cmd.Parameters.AddWithValue("@EmailOrPhone", user.EmailOrPhone);
                cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                cmd.Parameters.AddWithValue("@Role", user.Role);
                cmd.Parameters.AddWithValue("@IsVerified", user.IsVerified);
                cmd.Parameters.AddWithValue("@CreatedAt", user.CreatedAt);
                cmd.Parameters.AddWithValue("@CompanyId", user.CompanyId);

                // Execute and get inserted ID
                var userId = (int)await cmd.ExecuteScalarAsync();
                user.UserId = userId;

                return user;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                throw;
            }
        }
        public async Task<User> CreateUserAsync(User user)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                using var cmd = new SqlCommand("usp_CreateUser", conn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 30
                };

                cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = user.Name;
                cmd.Parameters.Add("@EmailOrPhone", SqlDbType.NVarChar, 100).Value = user.EmailOrPhone;
                cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 200).Value = user.PasswordHash;
                cmd.Parameters.Add("@Role", SqlDbType.NVarChar, 50).Value = user.Role;
                cmd.Parameters.Add("@IsVerified", SqlDbType.Bit).Value = user.IsVerified;
                cmd.Parameters.Add("@CreatedAt", SqlDbType.DateTime).Value = user.CreatedAt;

                var userIdParam = new SqlParameter("@UserId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(userIdParam);

                await cmd.ExecuteNonQueryAsync();
                user.UserId = (int)userIdParam.Value;

                return user;
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"General Error: {ex.Message}");
                throw;
            }
        }
        public async Task<User> CreateUserWithRolesAsync(User user)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            using var transaction = conn.BeginTransaction();

            try
            {
                // Step 1: Use default CompanyId if null (e.g., system placeholder)
                int companyId = (user.CompanyId ?? 0) > 0 ? user.CompanyId.Value : 1;

                // Step 2: Create User
                using var cmd = new SqlCommand("usp_CreateUser1", conn, transaction)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@Name", user.Name);
                cmd.Parameters.AddWithValue("@EmailOrPhone", user.EmailOrPhone);
                cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                cmd.Parameters.AddWithValue("@Role", user.Role);
                cmd.Parameters.AddWithValue("@IsVerified", user.IsVerified);
                cmd.Parameters.AddWithValue("@CompanyId", companyId);
                cmd.Parameters.AddWithValue("@CreatedAt", user.CreatedAt);
                var userIdParam = new SqlParameter("@UserId", SqlDbType.Int) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(userIdParam);

                await cmd.ExecuteNonQueryAsync();
                user.UserId = (int)userIdParam.Value;
                user.CompanyId = companyId; // make sure object is updated

                // Step 3: Ensure SuperAdmin exists for this company
                string checkSuperAdmin = @"SELECT COUNT(1) FROM RoleList 
                                   WHERE RoleName = 'SuperAdmin' AND CompanyId = @CompanyId";
                int superAdminExists = await conn.ExecuteScalarAsync<int>(
                    checkSuperAdmin, new { CompanyId = companyId }, transaction);

                if (superAdminExists == 0)
                {
                    string insertSuperAdmin = @"
            INSERT INTO RoleList (RoleName, CompanyId, Description, CreatedBy, CreatedAt)
            VALUES ('SuperAdmin', @CompanyId, 'Full system access', @CreatedBy, GETDATE())";
                    await conn.ExecuteAsync(insertSuperAdmin,
                        new { CompanyId = companyId, CreatedBy = user.Name }, transaction);
                }

                // Step 4: Assign SuperAdmin to the new user
                string assignRole = @"
        INSERT INTO EmployeeRoleMapping (EmployeeId, RoleId, CompanyId, AssignedAt, AssignedBy, RoleName, EmployeeName)
        SELECT @UserId, RoleId, @CompanyId, GETDATE(), @AssignedBy, 'SuperAdmin', @EmployeeName
        FROM RoleList
        WHERE RoleName = 'SuperAdmin' AND CompanyId = @CompanyId";
                await conn.ExecuteAsync(assignRole,
                    new { UserId = user.UserId, CompanyId = companyId, AssignedBy = user.Name, EmployeeName = user.Name }, transaction);

                await transaction.CommitAsync();
                return user;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        public async Task UpdateVerificationAsync(string emailOrPhone)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                using var cmd = new SqlCommand("usp_UpdateVerificationStatus", conn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 30
                };

                cmd.Parameters.Add("@EmailOrPhone", SqlDbType.NVarChar, 100).Value = emailOrPhone;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"General Error: {ex.Message}");
                throw;
            }
        }

        public async Task UpdatePasswordAsync(string contact, string hashedPassword)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                using var cmd = new SqlCommand("usp_UpdateUserPassword", conn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 30
                };

                cmd.Parameters.Add("@Contact", SqlDbType.NVarChar, 100).Value = contact;
                cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 200).Value = hashedPassword;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error while updating password: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while updating password: {ex.Message}");
                throw;
            }
        }

        public async Task SaveRefreshTokenAsync(RefreshToken token)
        {
            try
            {
                await _context.RefreshTokens.AddAsync(token);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException dbEx)
            {
                // Use a logger in real projects (ILogger), not Console.
                Console.WriteLine($"Database error while saving refresh token: {dbEx.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while saving refresh token: {ex.Message}");
                throw;
            }
        }

        public async Task<RefreshToken?> GetRefreshTokenAsync(string token)
        {
            try
            {
                return await _context.RefreshTokens
                    .Include(rt => rt.User) // Eager-load User info (assuming needed downstream)
                    .FirstOrDefaultAsync(rt => rt.Token == token && !rt.IsRevoked);
            }
            catch (Exception ex)
            {
                // Replace with ILogger in production
                Console.WriteLine($"Error fetching refresh token: {ex.Message}");
                throw;
            }
        }

        public async Task<List<RefreshToken>> GetAllActiveRefreshTokensAsync()
        {
            try
            {
                return await _context.RefreshTokens
                    .Include(rt => rt.User)
                    .Where(rt => !rt.IsRevoked && rt.ExpiresAt > DateTime.UtcNow)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                // Log the error (ILogger recommended in real projects)
                Console.WriteLine($"Error fetching active refresh tokens: {ex.Message}");
                throw; // or return new List<RefreshToken>() if you prefer to swallow the error
            }
        }

        public async Task RevokeRefreshTokenAsync(RefreshToken token)
        {
            try
            {
                token.IsRevoked = true;
                _context.RefreshTokens.Update(token);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException dbEx)
            {
                Console.WriteLine($"Database error during token revoke: {dbEx.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error during token revoke: {ex.Message}");
                throw;
            }
        }

        public async Task SaveTrialAsync(UserTrial trial)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                using var cmd = new SqlCommand("usp_SaveUserTrial", conn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 30
                };

                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = trial.UserId;
                cmd.Parameters.Add("@TrialStart", SqlDbType.DateTime).Value = trial.TrialStart;
                cmd.Parameters.Add("@TrialEnd", SqlDbType.DateTime).Value = trial.TrialEnd;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error while saving trial: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while saving trial: {ex.Message}");
                throw;
            }
        }


        public async Task<UserTrial?> GetTrialByUserIdAsync(int userId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                using var cmd = new SqlCommand("usp_GetUserTrialByUserId", conn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 30
                };

                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return new UserTrial
                    {
                        TrialId = reader.GetInt32(reader.GetOrdinal("TrialId")),
                        UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                        TrialStart = reader.GetDateTime(reader.GetOrdinal("TrialStart")),
                        TrialEnd = reader.GetDateTime(reader.GetOrdinal("TrialEnd")),
                    };
                }

                return null;
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL error while fetching trial: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while fetching trial: {ex.Message}");
                throw;
            }
        }

        public async Task<User?> GetByIdAsync(int userId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                using var cmd = new SqlCommand("usp_GetUserById", conn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 30
                };

                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return new User
                    {
                        UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        EmailOrPhone = reader.GetString(reader.GetOrdinal("EmailOrPhone")),
                        PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                        Role = reader.GetString(reader.GetOrdinal("Role")),
                        IsVerified = reader.GetBoolean(reader.GetOrdinal("IsVerified")),
                        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                        ImageUrl = reader.IsDBNull(reader.GetOrdinal("ImageUrl"))
                            ? null
                            : reader.GetString(reader.GetOrdinal("ImageUrl"))
                    };
                }

                return null;
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error while fetching user by ID: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while fetching user by ID: {ex.Message}");
                throw;
            }
        }

        public async Task UpdateUserAsync(User user)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                using var cmd = new SqlCommand("usp_UpdateUser", conn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 30
                };

                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = user.UserId;
                cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = user.Name;
                cmd.Parameters.Add("@EmailOrPhone", SqlDbType.NVarChar, 100).Value = user.EmailOrPhone;
                cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 200).Value = user.PasswordHash ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Role", SqlDbType.NVarChar, 50).Value = user.Role;
                cmd.Parameters.Add("@IsVerified", SqlDbType.Bit).Value = user.IsVerified;

                int rows = await cmd.ExecuteNonQueryAsync();
                Console.WriteLine($"Updated rows: {rows}");
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error during user update: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error during user update: {ex.Message}");
                throw;
            }
        }
        public async Task SavePasswordResetTokenAsync(PasswordResetToken token)
        {
            try
            {
                await _context.PasswordResetTokens.AddAsync(token);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException dbEx)
            {
                Console.WriteLine($"Database error while saving reset token: {dbEx.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while saving reset token: {ex.Message}");
                throw;
            }
        }

        public async Task<PasswordResetToken?> GetValidPasswordResetTokenAsync(string token)
        {
            try
            {
                return await _context.PasswordResetTokens
                    .Include(t => t.User)
                    .FirstOrDefaultAsync(t =>
                        t.Token == token &&
                        !t.IsUsed &&
                        t.ExpiresAt > DateTime.UtcNow);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving valid password reset token: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> MarkPasswordResetTokenAsUsedAsync(int tokenId)
        {
            try
            {
                var token = await _context.PasswordResetTokens.FindAsync(tokenId);
                if (token == null)
                {
                    Console.WriteLine($"Password reset token with ID {tokenId} not found.");
                    return false;
                }

                token.IsUsed = true;

                // No need to call Update(token); EF tracks changes
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException dbEx)
            {
                Console.WriteLine($"Database error while marking token as used: {dbEx.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while marking token as used: {ex.Message}");
                return false;
            }
        }


        public async Task<EmployeeLogin?> GetByEmployeeIdAsync(int employeeId)
        {
            EmployeeLogin? employeeLogin = null;

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                using (var command = new SqlCommand("SELECT Id, FullName, WorkEmail, PortalAccessEnabled, CompanyId FROM Employees WHERE Id = @EmployeeId", connection))
                {
                    command.Parameters.AddWithValue("@EmployeeId", employeeId);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            employeeLogin = new EmployeeLogin
                            {
                                EmployeeId = reader.GetInt32(reader.GetOrdinal("Id")), // <-- maps from Employees.Id
                                FullName = reader["FullName"] as string,
                                Email = reader["WorkEmail"] as string, // <-- Employees table uses WorkEmail, not Email
                                IsActive = reader.GetBoolean(reader.GetOrdinal("PortalAccessEnabled")),
                                CompanyId = reader.GetInt32(reader.GetOrdinal("CompanyId"))
                            };
                        }
                    }
                }
            }

            return employeeLogin;
        }
        public async Task<EmployeeLogin?> GetByEmailAsync(string email)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var query = @"SELECT EmployeeId, FullName, Email, PasswordHash, IsActive ,CompanyId 
                      FROM EmployeeLogins
                      WHERE Email = @Email";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Email", email);

            using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync()) return null;

            return new EmployeeLogin
            {
                EmployeeId = reader.GetInt32(reader.GetOrdinal("EmployeeId")),
                FullName = reader["FullName"] as string ?? string.Empty,
                Email = reader["Email"] as string ?? string.Empty,
                PasswordHash = reader["PasswordHash"] as string ?? string.Empty,
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                 CompanyId = reader.GetInt32(reader.GetOrdinal("CompanyId"))
            };
        }

        public async Task<bool> SavePasswordAsync(int employeeId, string hashedPassword)
        {
            try
            {
                var emp = await GetByEmployeeIdAsync(employeeId)
                    ?? throw new Exception("Employee not found.");

                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                // ✅ Use CommandType.Text since this is a raw SQL statement
                using var cmd = new SqlCommand(@"
            INSERT INTO EmployeeLogins (EmployeeId,FullName ,Email, PasswordHash, IsActive, CompanyId,CreatedAt)
            VALUES (@EmployeeId, @FullName, @Email, @PasswordHash, @IsActive, @CompanyId, @CreatedAt)", conn)
                {
                    CommandType = CommandType.Text,
                    CommandTimeout = 30
                };

                cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = employeeId;
                cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = emp.FullName;
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = emp.Email;
                cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 200).Value = hashedPassword;
                cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = true;
                cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = emp.CompanyId; ;
                cmd.Parameters.Add("@CreatedAt", SqlDbType.DateTime).Value = DateTime.UtcNow;

                int rowsAffected = await cmd.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error while saving password: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while saving password: {ex.Message}");
                throw;
            }
        }
        public async Task<EmployeeLogin?> GetEmployeeLoginAsync(int employeeId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                var query = @"
            SELECT TOP 1 *
            FROM EmployeeLogins
            WHERE EmployeeId = @EmployeeId
            ORDER BY CreatedAt DESC;
        ";

                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = employeeId;

                using var reader = await cmd.ExecuteReaderAsync();

                if (!reader.HasRows)
                    return null;

                await reader.ReadAsync();

                return new EmployeeLogin
                {
                    Id = Convert.ToInt32(reader["Id"]),               
                    EmployeeId = Convert.ToInt32(reader["EmployeeId"]),
                    FullName = reader["FullName"]?.ToString(),
                    Email = reader["Email"]?.ToString(),
                    PasswordHash = reader["PasswordHash"]?.ToString(),
                    CompanyId = Convert.ToInt32(reader["CompanyId"]),
                    IsActive = Convert.ToBoolean(reader["IsActive"]),
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetEmployeeLoginAsync failed: {ex.Message}");
                throw;
            }
        }
        public async Task<string> GetEmployeeNameByIdAsync(int employeeId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();
                using var cmd = new SqlCommand("SELECT FullName FROM Employees WHERE Id = @Id", conn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 30
                };
                cmd.Parameters.Add("@EmployeeId", SqlDbType.Int).Value = employeeId;
                return (string)await cmd.ExecuteScalarAsync() ?? "Unknown";
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error while fetching employee name: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while fetching employee name: {ex.Message}");
                throw;
            }
        }
        public async Task<Employee> GetEmployeeByWorkEmailAsync(string workEmail)
        {
            try
            {
                return await _context.Employees
                    .FirstOrDefaultAsync(e => e.WorkEmail == workEmail);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching employee by work email: {ex.Message}");
                throw;
            }
        }

        public async Task<EmployeeLogin?> GetLoginWithEmployeeInfoAsync(string workEmail)
        {
            try
            {
                return await _context.EmployeeLogins
                    .Include(el => el.EmployeeId) // Eager-load Employee info
                    .FirstOrDefaultAsync(el => el.Email == workEmail);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching employee login with employee info: {ex.Message}");
                throw;
            }
        }


        public async Task<EmployeeLogin?> GetByWorkEmailAsync(string workEmail)
        {
            EmployeeLogin? employee = null;

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                var query = @"
            SELECT Id, EmployeeId, FullName, Email, PasswordHash, IsActive,CompanyId, CreatedAt
            FROM EmployeeLogins
            WHERE Email = @Email";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Email", workEmail);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            employee = new EmployeeLogin
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                EmployeeId = reader.GetInt32(reader.GetOrdinal("EmployeeId")),
                                FullName = reader["FullName"] as string ?? string.Empty,
                                Email = reader["Email"] as string ?? string.Empty,
                                PasswordHash = reader["PasswordHash"] as string ?? string.Empty,
                                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                                CompanyId = reader.GetInt32(reader.GetOrdinal("CompanyId")),
                                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                            };
                        }
                    }
                }
            }

            return employee;
        }
        public async Task<EmployeeLogin?> EmployeeLoginAsync(string Email)
        {
            // Use Microsoft.Data.SqlClient.SqlConnection instead of System.Data.SqlClient.SqlConnection
            using var connection = new Microsoft.Data.SqlClient.SqlConnection(_connectionString);

            var command = new Microsoft.Data.SqlClient.SqlCommand(
                "SELECT * FROM EmployeeLogins WHERE Email = @Email", connection);

            command.Parameters.AddWithValue("@Email", Email);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new EmployeeLogin
                {
                    EmployeeId = reader.GetInt32(reader.GetOrdinal("EmployeeId")),
                    Email = reader.GetString(reader.GetOrdinal("Email")),
                    // map other properties here
                };
            }

            return null;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync(int companyId)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
           var sql = @"SELECT UserId, Name, EmailOrPhone, Role, IsVerified, CreatedAt, ImageUrl, CompanyId FROM Users Where CompanyId=@CompanyId";
            return await conn.QueryAsync<User>(sql , new {CompanyId=companyId});
        }

        public async Task<string> GetAllEmployeeByUserId(int userId)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var sql = @"
SELECT 
    u.UserId,
    STRING_ESCAPE(u.Name, 'json') AS UserName,
    CAST(
        JSON_QUERY(
            ISNULL(
                (
                    SELECT 
                        e.Id AS EmployeeId,
                        STRING_ESCAPE(e.FullName, 'json') AS EmployeeName
                    FROM Employees e
                    WHERE e.CompanyId = u.CompanyId
                    FOR JSON PATH
                ), '[]'
            )
        ) AS NVARCHAR(MAX)
    ) AS Employees
FROM Users u
WHERE u.UserId = @UserId
FOR JSON PATH, WITHOUT_ARRAY_WRAPPER;
";

            var resultObj = await conn.ExecuteScalarAsync(sql, new { UserId = userId });
            var result = resultObj?.ToString() ?? "{}";

            return result;
        }


        public async Task<int> SaveEmployeeLoginLocationAsync(EmployeeLoginLocation location)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                var sql = @"
            INSERT INTO EmployeeLoginLocations (EmployeeLoginId, Latitude, Longitude, CreatedAt)
            VALUES (@EmployeeLoginId, @Latitude, @Longitude, @CreatedAt);
            SELECT SCOPE_IDENTITY();";

                var id = await conn.ExecuteScalarAsync<int>(sql, new
                {
                    location.EmployeeLoginId,
                    location.Latitude,
                    location.Longitude,
                    location.CreatedAt
                });

                return id;
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error while saving login location: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while saving login location: {ex.Message}");
                throw;
            }
        }
        public async Task<EmployeeLoginLocation?> GetLatestLoginLocationAsync(int employeeLoginId)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var sql = @"
        SELECT TOP 1 Id, EmployeeLoginId, Latitude, Longitude, CreatedAt
        FROM EmployeeLoginLocations
        WHERE EmployeeLoginId = @EmployeeLoginId
        ORDER BY CreatedAt DESC;";

            return await conn.QueryFirstOrDefaultAsync<EmployeeLoginLocation>(sql, new { EmployeeLoginId = employeeLoginId });
        }
        public async Task<EmployeeLogin?> GetEmployeeLoginByEmployeeIdAsync(int employeeId)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var sql = @"SELECT Id, EmployeeId, FullName, Email, PasswordHash, IsActive, CreatedAt, CompanyId
                FROM EmployeeLogins
                WHERE EmployeeId = @EmployeeId";

            return await conn.QueryFirstOrDefaultAsync<EmployeeLogin>(sql, new { EmployeeId = employeeId });
        }

        public async Task<EmployeeLogin> CreateEmployeeLoginAsync(EmployeeLogin login)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var sql = @"
    INSERT INTO EmployeeLogins (EmployeeId, FullName, Email, PasswordHash, IsActive, CreatedAt, CompanyId)
    VALUES (@EmployeeId, @FullName, @Email, @PasswordHash, @IsActive, @CreatedAt, @CompanyId);
    SELECT CAST(SCOPE_IDENTITY() as int);";

            var newId = await conn.ExecuteScalarAsync<int>(sql, login);
            login.Id = newId;
            return login;
        }
        public async Task<UserTrial> UpdateUserTrialAsync(int userId, int subscriptionId, DateTime paymentDate)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            using var transaction = conn.BeginTransaction();

            try
            {
                _logger.LogInformation("🔹 UpdateUserTrialAsync started for UserId: {UserId}, SubscriptionId: {SubscriptionId}", userId, subscriptionId);

                // 1️⃣ Fetch subscription details
                var subscription = await conn.QueryFirstOrDefaultAsync<SubscriptionModel>(
                    @"SELECT SubscriptionId, StartDate, EndDate 
              FROM Subscription 
              WHERE SubscriptionId = @SubscriptionId",
                    new { SubscriptionId = subscriptionId },
                    transaction);

                if (subscription == null)
                {
                    _logger.LogWarning("❌ Subscription not found for SubscriptionId: {SubscriptionId}", subscriptionId);
                    throw new Exception("Subscription not found");
                }

                _logger.LogInformation("✅ Subscription fetched. StartDate: {StartDate}, EndDate: {EndDate}", subscription.StartDate, subscription.EndDate);

                // 2️⃣ Determine trial start and end
                var trialStart = paymentDate;
                var duration = (subscription.EndDate - subscription.StartDate).Days;
                var trialEnd = trialStart.AddDays(duration);

                _logger.LogInformation("📅 Calculated TrialStart: {TrialStart}, TrialEnd: {TrialEnd}, DurationDays: {DurationDays}", trialStart, trialEnd, duration);

                // 3️⃣ Check if user already has a trial
                var existingTrial = await conn.QueryFirstOrDefaultAsync<UserTrial>(
                    @"SELECT TrialId, UserId, TrialStart, TrialEnd 
              FROM UserTrials 
              WHERE UserId = @UserId",
                    new { UserId = userId },
                    transaction);

                if (existingTrial != null)
                {
                    _logger.LogInformation("🔄 Existing trial found. Updating...");

                    var updateSql = @"
                UPDATE UserTrials
                SET TrialStart = @TrialStart, TrialEnd = @TrialEnd
                WHERE UserId = @UserId";

                    var rowsAffected = await conn.ExecuteAsync(updateSql, new { TrialStart = trialStart, TrialEnd = trialEnd, UserId = userId }, transaction);
                    _logger.LogInformation("✅ Updated {RowsAffected} row(s) in UserTrial table", rowsAffected);

                    existingTrial.TrialStart = trialStart;
                    existingTrial.TrialEnd = trialEnd;

                    await transaction.CommitAsync();
                    _logger.LogInformation("🎯 Transaction committed. Trial updated successfully for UserId: {UserId}", userId);
                    return existingTrial;
                }
                else
                {
                    _logger.LogInformation("➕ No existing trial. Inserting new trial...");

                    var insertSql = @"
                INSERT INTO UserTrials (UserId, TrialStart, TrialEnd)
                VALUES (@UserId, @TrialStart, @TrialEnd);
                SELECT CAST(SCOPE_IDENTITY() as int);";

                    var trialId = await conn.ExecuteScalarAsync<int>(insertSql,
                        new { UserId = userId, TrialStart = trialStart, TrialEnd = trialEnd }, transaction);

                    _logger.LogInformation("✅ New trial inserted with TrialId: {TrialId}", trialId);

                    await transaction.CommitAsync();
                    _logger.LogInformation("🎯 Transaction committed. Trial inserted successfully for UserId: {UserId}", userId);

                    return new UserTrial
                    {
                        TrialId = trialId,
                        UserId = userId,
                        TrialStart = trialStart,
                        TrialEnd = trialEnd
                    };
                }
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "❌ Error updating/inserting trial for UserId: {UserId}, SubscriptionId: {SubscriptionId}", userId, subscriptionId);
                throw;
            }
        }
        public async Task<List<Employee>> GetAllEmployeeByCompanyIdAsync(int companyId)
        {
            var employees = new List<Employee>();

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                var query = @"
            SELECT Id, EmployeeCode, FullName, WorkEmail
            FROM Employees
            WHERE CompanyId = @CompanyId";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CompanyId", companyId);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var employee = new Employee
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                EmployeeCode = reader["EmployeeCode"] as string ?? string.Empty,
                                FullName = reader["FullName"] as string ?? string.Empty,
                                WorkEmail = reader["WorkEmail"] as string ?? string.Empty
                            };

                            employees.Add(employee);
                        }
                    }
                }
            }

            return employees;
        }
    }
}
