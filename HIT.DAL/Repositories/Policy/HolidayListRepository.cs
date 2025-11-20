using HIT.DAL.Interfaces.Policy;
using HIT.DAL.Models.Policy;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Policy
{
    public class HolidayListRepository : IHolidayListRepository
    {
        private readonly string _connectionString;

        public HolidayListRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<int> AddHolidayAsync(HolidayListMaster model)
        {
            model.HolidayId = 0; // new record
            return await InsertOrUpdateHolidayAsync(model);
        }

        public async Task<bool> UpdateHolidayAsync(HolidayListMaster model)
        {
            var result = await InsertOrUpdateHolidayAsync(model);
            return result > 0;
        }

        private async Task<int> InsertOrUpdateHolidayAsync(HolidayListMaster model)
        {
            try
            {
                using SqlConnection connection = new(_connectionString);
                await connection.OpenAsync();

                string sql;
                if (model.HolidayId == 0) // Insert
                {
                    sql = @"
                        INSERT INTO HolidayListMaster
                        (HolidayName, HolidayDate, HolidayType, Description, IsOptional, IsRecurring, IsActive, IsRestricted, WorkLocationId, CompanyId, CreatedBy, CreatedOn)
                        OUTPUT INSERTED.HolidayId
                        VALUES (@HolidayName, @HolidayDate, @HolidayType, @Description, @IsOptional, @IsRecurring, @IsActive, @IsRestricted, @WorkLocationId, @CompanyId, @CreatedBy, GETDATE())
                    ";
                }
                else // Update
                {
                    sql = @"
                        UPDATE HolidayListMaster
                        SET HolidayName = @HolidayName,
                            HolidayDate = @HolidayDate,
                            HolidayType = @HolidayType,
                            Description = @Description,
                            IsOptional = @IsOptional,
                            IsRecurring = @IsRecurring,
                            IsActive = @IsActive,
                            IsRestricted = @IsRestricted,
                            WorkLocationId = @WorkLocationId,
                            CompanyId = @CompanyId,
                            UpdatedBy = @UpdatedBy,
                            UpdatedOn = GETDATE()
                        WHERE HolidayId = @HolidayId
                          AND CompanyId = @CompanyId;

                        SELECT @HolidayId;
                    ";
                }

                using SqlCommand command = new(sql, connection);
                command.Parameters.AddWithValue("@HolidayId", model.HolidayId);
                command.Parameters.AddWithValue("@HolidayName", model.HolidayName);
                command.Parameters.AddWithValue("@HolidayDate", model.HolidayDate);
                command.Parameters.AddWithValue("@HolidayType", model.HolidayType ?? string.Empty);
                command.Parameters.AddWithValue("@Description", model.Description ?? string.Empty);
                command.Parameters.AddWithValue("@IsOptional", model.IsOptional);
                command.Parameters.AddWithValue("@IsRecurring", model.IsRecurring);
                command.Parameters.AddWithValue("@IsActive", model.IsActive);
                command.Parameters.AddWithValue("@IsRestricted", model.IsRestricted);
                command.Parameters.AddWithValue("@WorkLocationId", model.WorkLocationId);
                command.Parameters.AddWithValue("@CompanyId", model.CompanyId);
                command.Parameters.AddWithValue("@CreatedBy", model.CreatedBy);
                command.Parameters.AddWithValue("@UpdatedBy", (object?)model.UpdatedBy ?? DBNull.Value);

                var result = await command.ExecuteScalarAsync();
                return Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[InsertOrUpdateHolidayAsync] Error: {ex.Message}");
                throw;
            }
        }

        public async Task<List<HolidayListMaster>> GetAllHolidaysAsync(int companyId)
        {
            var holidays = new List<HolidayListMaster>();

            try
            {
                using SqlConnection connection = new(_connectionString);
                string sql = @"SELECT * FROM HolidayListMaster WHERE CompanyId = @CompanyId ORDER BY HolidayDate";

                using SqlCommand command = new(sql, connection);
                command.Parameters.AddWithValue("@CompanyId", companyId);

                await connection.OpenAsync();
                using SqlDataReader reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    holidays.Add(MapHoliday(reader));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetAllHolidaysAsync] Error: {ex.Message}");
                throw;
            }

            return holidays;
        }

        public async Task<HolidayListMaster?> GetHolidayByIdAsync(int holidayId, int companyId)
        {
            HolidayListMaster? holiday = null;

            try
            {
                using SqlConnection connection = new(_connectionString);
                string sql = @"SELECT * FROM HolidayListMaster WHERE HolidayId = @HolidayId AND CompanyId = @CompanyId";

                using SqlCommand command = new(sql, connection);
                command.Parameters.AddWithValue("@HolidayId", holidayId);
                command.Parameters.AddWithValue("@CompanyId", companyId);

                await connection.OpenAsync();
                using SqlDataReader reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    holiday = MapHoliday(reader);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetHolidayByIdAsync] Error: {ex.Message}");
                throw;
            }

            return holiday;
        }

        public async Task<bool> DeleteHolidayAsync(int holidayId, int companyId)
        {
            try
            {
                using SqlConnection connection = new(_connectionString);
                string sql = @"DELETE FROM HolidayListMaster WHERE HolidayId = @HolidayId AND CompanyId = @CompanyId";

                using SqlCommand command = new(sql, connection);
                command.Parameters.AddWithValue("@HolidayId", holidayId);
                command.Parameters.AddWithValue("@CompanyId", companyId);

                await connection.OpenAsync();
                int rowsAffected = await command.ExecuteNonQueryAsync();

                Console.WriteLine($"[DeleteHolidayAsync] rowsAffected: {rowsAffected}");
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DeleteHolidayAsync] Error: {ex.Message}");
                throw;
            }
        }

        public async Task<HolidayListMaster?> GetHolidayByDateAsync(DateTime holidayDate, int companyId)
        {
            HolidayListMaster? holiday = null;

            try
            {
                using SqlConnection connection = new(_connectionString);
                string sql = @"
                    SELECT *
                    FROM HolidayListMaster
                    WHERE CAST(HolidayDate AS DATE) = @HolidayDate
                      AND CompanyId = @CompanyId
                ";

                using SqlCommand command = new(sql, connection);
                command.Parameters.AddWithValue("@HolidayDate", holidayDate.Date);
                command.Parameters.AddWithValue("@CompanyId", companyId);

                await connection.OpenAsync();
                using SqlDataReader reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    holiday = MapHoliday(reader);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetHolidayByDateAsync] Error: {ex.Message}");
                throw;
            }

            return holiday;
        }

        private HolidayListMaster MapHoliday(SqlDataReader reader)
        {
            return new HolidayListMaster
            {
                HolidayId = Convert.ToInt32(reader["HolidayId"]),
                HolidayName = reader["HolidayName"].ToString(),
                HolidayDate = Convert.ToDateTime(reader["HolidayDate"]),
                HolidayType = reader["HolidayType"].ToString(),
                IsRestricted = Convert.ToBoolean(reader["IsRestricted"]),
                IsOptional = reader["IsOptional"] != DBNull.Value && Convert.ToBoolean(reader["IsOptional"]),
                IsRecurring = Convert.ToBoolean(reader["IsRecurring"]),
                IsActive = Convert.ToBoolean(reader["IsActive"]),
                WorkLocationId = Convert.ToInt32(reader["WorkLocationId"]),
                CompanyId = Convert.ToInt32(reader["CompanyId"]),
                Description = reader["Description"]?.ToString(),
                CreatedBy = reader["CreatedBy"] != DBNull.Value ? Convert.ToInt32(reader["CreatedBy"]) : 0,
                UpdatedBy = reader["UpdatedBy"] != DBNull.Value ? Convert.ToInt32(reader["UpdatedBy"]) : null,
                CreatedOn = reader["CreatedOn"] != DBNull.Value ? Convert.ToDateTime(reader["CreatedOn"]) : DateTime.MinValue,
                UpdatedOn = reader["UpdatedOn"] != DBNull.Value ? Convert.ToDateTime(reader["UpdatedOn"]) : (DateTime?)null
            };
        }
    }
}
