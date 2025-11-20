using HIT.DAL.Interfaces.Salary;
using HIT.DAL.Models.Salary;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Salary
{
    public class OrgComponentConfigRepository : IOrgComponentConfigRepository
    {
        private readonly string _connectionString;

        public OrgComponentConfigRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<OrgComponentConfig>> GetComponentConfigsByOrgAsync(int orgId)
        {
            try
            {
                var list = new List<OrgComponentConfig>();
                var query = @"SELECT ComponentConfigId, OrgId, ComponentName, IsEnabled, CalculationType, 
                                     PercentageValue, FixedAmount, CompanyId
                              FROM OrgComponentConfig
                              WHERE OrgId = @OrgId";

                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@OrgId", orgId);

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    list.Add(new OrgComponentConfig
                    {
                        ComponentConfigId = reader.GetInt32(0),
                        OrgId = reader.GetInt32(1),
                        ComponentName = reader.GetString(2),
                        IsEnabled = reader.GetBoolean(3),
                        CalculationType = reader.GetInt32(4),
                        PercentageValue = reader.IsDBNull(5) ? null : reader.GetDecimal(5),
                        FixedAmount = reader.IsDBNull(6) ? null : reader.GetDecimal(6),
                        CompanyId = reader.GetInt32(7)
                    });
                }
                return list;
            }
            catch (Exception ex)
            {
                // TODO: log exception here
                throw new Exception($"Error in GetComponentConfigsByOrgAsync: {ex.Message}", ex);
            }
        }

        public async Task<bool> BulkUpsertComponentConfigsAsync(List<OrgComponentConfig> components)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                foreach (var item in components)
                {
                    var query = @"
                        MERGE OrgComponentConfig AS target
                        USING (SELECT @ComponentConfigId AS ComponentConfigId) AS source
                        ON target.ComponentConfigId = source.ComponentConfigId
                        WHEN MATCHED THEN
                            UPDATE SET OrgId = @OrgId,
                                       ComponentName = @ComponentName,
                                       IsEnabled = @IsEnabled,
                                       CalculationType = @CalculationType,
                                       PercentageValue = @PercentageValue,
                                       FixedAmount = @FixedAmount,
                                       CompanyId = @CompanyId
                        WHEN NOT MATCHED THEN
                            INSERT (OrgId, ComponentName, IsEnabled, CalculationType, PercentageValue, FixedAmount, CompanyId)
                            VALUES (@OrgId, @ComponentName, @IsEnabled, @CalculationType, @PercentageValue, @FixedAmount, @CompanyId);";

                    using var cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ComponentConfigId", item.ComponentConfigId);
                    cmd.Parameters.AddWithValue("@OrgId", item.OrgId);
                    cmd.Parameters.AddWithValue("@ComponentName", item.ComponentName);
                    cmd.Parameters.AddWithValue("@IsEnabled", item.IsEnabled);
                    cmd.Parameters.AddWithValue("@CalculationType", item.CalculationType);
                    cmd.Parameters.AddWithValue("@PercentageValue", (object?)item.PercentageValue ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@FixedAmount", (object?)item.FixedAmount ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CompanyId", item.CompanyId);

                    await cmd.ExecuteNonQueryAsync();
                }

                return true;
            }
            catch (Exception ex)
            {
                // TODO: log exception here
                throw new Exception($"Error in BulkUpsertComponentConfigsAsync: {ex.Message}", ex);
            }
        }

        public async Task<OrgComponentConfig?> GetByIdAsync(int id)
        {
            try
            {
                var query = @"SELECT ComponentConfigId, OrgId, ComponentName, IsEnabled, CalculationType, 
                                     PercentageValue, FixedAmount, CompanyId
                              FROM OrgComponentConfig
                              WHERE ComponentConfigId = @Id";

                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return new OrgComponentConfig
                    {
                        ComponentConfigId = reader.GetInt32(0),
                        OrgId = reader.GetInt32(1),
                        ComponentName = reader.GetString(2),
                        IsEnabled = reader.GetBoolean(3),
                        CalculationType = reader.GetInt32(4),
                        PercentageValue = reader.IsDBNull(5) ? null : reader.GetDecimal(5),
                        FixedAmount = reader.IsDBNull(6) ? null : reader.GetDecimal(6),
                        CompanyId = reader.GetInt32(7)
                    };
                }
                return null;
            }
            catch (Exception ex)
            {
                // TODO: log exception here
                throw new Exception($"Error in GetByIdAsync: {ex.Message}", ex);
            }
        }
        public async Task<IEnumerable<OrgComponentConfig>> GetComponentConfigsByCompanyAsync(int companyId)
        {
            try
            {
                var list = new List<OrgComponentConfig>();
                var query = @"SELECT ComponentConfigId, OrgId, ComponentName, IsEnabled, CalculationType, 
                             PercentageValue, FixedAmount, CompanyId
                      FROM OrgComponentConfig
                      WHERE CompanyId = @CompanyId";

                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CompanyId", companyId);

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    list.Add(new OrgComponentConfig
                    {
                        ComponentConfigId = reader.GetInt32(0),
                        OrgId = reader.GetInt32(1),
                        ComponentName = reader.GetString(2),
                        IsEnabled = reader.GetBoolean(3),
                        CalculationType = reader.GetInt32(4),
                        PercentageValue = reader.IsDBNull(5) ? null : reader.GetDecimal(5),
                        FixedAmount = reader.IsDBNull(6) ? null : reader.GetDecimal(6),
                        CompanyId = reader.GetInt32(7)
                    });
                }
                return list;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error in GetComponentConfigsByCompanyAsync: {ex.Message}", ex);
            }
        }

        public async Task<OrgComponentConfig?> UpdateByIdAsync(int id, OrgComponentConfig dto)
        {
            try
            {
                var query = @"UPDATE OrgComponentConfig
                              SET OrgId = @OrgId,
                                  ComponentName = @ComponentName,
                                  IsEnabled = @IsEnabled,
                                  CalculationType = @CalculationType,
                                  PercentageValue = @PercentageValue,
                                  FixedAmount = @FixedAmount,
                                  CompanyId = @CompanyId
                              WHERE ComponentConfigId = @Id";

                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@OrgId", dto.OrgId);
                cmd.Parameters.AddWithValue("@ComponentName", dto.ComponentName);
                cmd.Parameters.AddWithValue("@IsEnabled", dto.IsEnabled);
                cmd.Parameters.AddWithValue("@CalculationType", dto.CalculationType);
                cmd.Parameters.AddWithValue("@PercentageValue", (object?)dto.PercentageValue ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FixedAmount", (object?)dto.FixedAmount ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CompanyId", dto.CompanyId);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                return await GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                // TODO: log exception here
                throw new Exception($"Error in UpdateByIdAsync: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeleteByIdAsync(int id)
        {
            try
            {
                var query = "DELETE FROM OrgComponentConfig WHERE ComponentConfigId = @Id";

                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                await conn.OpenAsync();
                var rows = await cmd.ExecuteNonQueryAsync();

                return rows > 0;
            }
            catch (Exception ex)
            {
                // TODO: log exception here
                throw new Exception($"Error in DeleteByIdAsync: {ex.Message}", ex);
            }
        }
    }
}
