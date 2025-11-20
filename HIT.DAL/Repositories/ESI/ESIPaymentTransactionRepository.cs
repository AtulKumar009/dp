using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.ESI;
using HIT.DAL.Models.ESI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.ESI
{
    public class ESIPaymentTransactionRepository :BaseRepository ,IESIPaymentTransactionRepository
    {

        public async Task<List<ESIPaymentTransaction>> GetAllESIPaymentTransactionAsync(int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = @"
                   SELECT * FROM ESIPaymentTransaction WHERE CompanyId =@CompanyId;
               ";
                var result = await connection.QueryAsync<ESIPaymentTransaction>(sql, new { CompanyId = companyId });
                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetAllESIPaymentTransactionAsync failed: " + ex.Message);
                throw;
            }
        }
        public async Task<ESIPaymentTransaction?> GetESIPaymentTransactionByIdAsync(int paymentId, int companyId)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = @"
            SELECT * FROM ESIPaymentTransaction 
            WHERE PaymentId = @PaymentId AND CompanyId = @CompanyId;
        ";
                var result = await connection.QuerySingleOrDefaultAsync<ESIPaymentTransaction>(sql, new { PaymentId = paymentId, CompanyId = companyId });
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetESIPaymentTransactionByIdAsync failed: " + ex.Message);
                throw;
            }
        }
        public async Task<int> CreateESIPaymentTransactionAsync(ESIPaymentTransaction eSIPaymentTransaction)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();
                var sql = @"
            INSERT INTO ESIPaymentTransaction
            (
                CompanyId, Month, Year, TotalEmployeeContribution, 
                TotalEmployerContribution, GrandTotal, TRRN, PaymentDate, 
                CreatedBy, CreatedAt
            )
            VALUES
            (
                @CompanyId, @Month, @Year, @TotalEmployeeContribution, 
                @TotalEmployerContribution, @GrandTotal, @TRRN, @PaymentDate, 
                @CreatedBy, @CreatedAt
            );
            SELECT CAST(SCOPE_IDENTITY() as int);
        ";
                var id = await connection.QuerySingleAsync<int>(sql, eSIPaymentTransaction);
                return id;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] CreateESIPaymentTransactionAsync failed: " + ex.Message);
                throw;
            }
        }

    }
}
