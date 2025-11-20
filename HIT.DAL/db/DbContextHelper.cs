using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;


namespace HIT.DAL.db
{
    public static class DbContextHelper
    {
        private static string? _connectionString;

        public static void Initialize(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(_connectionString))
                throw new InvalidOperationException("Database connection string is missing or invalid.");
        }

        public static SqlConnection GetConnection()
        {
            if (string.IsNullOrWhiteSpace(_connectionString))
                throw new InvalidOperationException("DbContextHelper is not initialized. Call Initialize() first.");

            return new SqlConnection(_connectionString);
        }
    }
}
