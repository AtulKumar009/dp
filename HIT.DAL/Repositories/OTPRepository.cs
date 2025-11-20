using HIT.DAL.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories
{
    public class OTPRepository : IOTPRepository
    {
        private readonly string _connectionString;

        public OTPRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        public async Task SaveOtpAsync(string contact, string otp)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                using var cmd = new SqlCommand("usp_SaveOtp", conn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 30
                };

                cmd.Parameters.Add("@Contact", SqlDbType.NVarChar, 100).Value = contact;
                cmd.Parameters.Add("@Otp", SqlDbType.NVarChar, 10).Value = otp;
                cmd.Parameters.Add("@CreatedAt", SqlDbType.DateTime).Value = DateTime.UtcNow;
                cmd.Parameters.Add("@ExpiresAt", SqlDbType.DateTime).Value = DateTime.UtcNow.AddMinutes(5);

                await cmd.ExecuteNonQueryAsync();
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL error while saving OTP: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while saving OTP: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> ValidateOtpAsync(string contact, string otp)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                using var cmd = new SqlCommand("usp_ValidateOtp", conn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 30
                };

                cmd.Parameters.Add("@Contact", SqlDbType.NVarChar, 100).Value = contact;
                cmd.Parameters.Add("@Otp", SqlDbType.NVarChar, 10).Value = otp;

                var count = (int)await cmd.ExecuteScalarAsync();
                return count > 0;
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL error during OTP validation: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error during OTP validation: {ex.Message}");
                throw;
            }
        }


        public async Task MarkOtpUsedAsync(string contact, string otp)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                using var cmd = new SqlCommand("usp_MarkOtpUsed", conn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 30
                };

                cmd.Parameters.Add("@Contact", SqlDbType.NVarChar, 100).Value = contact;
                cmd.Parameters.Add("@Otp", SqlDbType.NVarChar, 10).Value = otp;

                int affected = await cmd.ExecuteNonQueryAsync();

                if (affected == 0)
                {
                    Console.WriteLine($"No OTP updated — possibly already used or invalid: {contact}, {otp}");
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL error marking OTP as used: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error marking OTP as used: {ex.Message}");
                throw;
            }
        }
    }

}
