using System;
using System.Data;
using System.Threading.Tasks;
using HIT.DAL.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using HIT.Common.Interfaces;

namespace HIT.DAL.Repositories
{
    public class OTPService : IOTPService
    {
        private readonly IEmailService _emailService;
        private readonly IConfiguration _config;

        public OTPService(IEmailService emailService, IConfiguration config)
        {
            _emailService = emailService;
            _config = config;
        }

        public string GenerateOtp()
        {
            return new Random().Next(1000, 9999).ToString();
        }

        public async Task SaveOtpAsync(string contact, string otp)
        {
            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();

            var query = @"INSERT INTO OTPLogs (Contact, OTP, CreatedAt, ExpiresAt, IsUsed)
                          VALUES (@Contact, @OTP, @CreatedAt, @ExpiresAt, 0)";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Contact", contact);
            cmd.Parameters.AddWithValue("@OTP", otp);
            cmd.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow);
            cmd.Parameters.AddWithValue("@ExpiresAt", DateTime.UtcNow.AddMinutes(5));

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task SendOtpAsync(string contact, string otp)
        {
            if (contact.Contains("@"))
            {
                var subject = "Your OTP Code";
                var body = $"<p>📨 Your OTP is: <strong>{otp}</strong></p>";

                var success = await _emailService.SendEmailAsync(contact, subject, body);
                Console.WriteLine(success ? $"✅ OTP email sent to {contact}" : $"❌ Failed to send OTP to {contact}");
            }
            else
            {
                Console.WriteLine($"🟡 SMS (mock): Sending OTP {otp} to phone {contact}");
            }
        }
    }
}
