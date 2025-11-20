using HIT.DAL.Interfaces.Attendance;
using HIT.DAL.Models.EmployeeEntity;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace HIT.DAL.Repositories.Attendance
{
    public class WeekendPolicyMappingRepository : IWeekendPolicyMappingRepository
    {
        private readonly string _connectionString;

        public WeekendPolicyMappingRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<int> AddMappingAsync(WeekendPolicyMapping mapping)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                using SqlCommand cmd = new SqlCommand("usp_InsertWeekendPolicyMapping", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@WeekendPolicyId", mapping.WeekendPolicyId);
                cmd.Parameters.AddWithValue("@DepartmentId", (object?)mapping.DepartmentId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LocationId", (object?)mapping.LocationId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EmployeeId", (object?)mapping.EmployeeId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsDefault", mapping.IsDefault);
                cmd.Parameters.AddWithValue("@EffectiveFrom", mapping.EffectiveFrom);
                cmd.Parameters.AddWithValue("@EffectiveTo", (object?)mapping.EffectiveTo ?? DBNull.Value);

                // ✅ Fix: Don't set a value for output param!
                SqlParameter outputParam = new SqlParameter("@NewMappingId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outputParam);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                return outputParam.Value != DBNull.Value ? Convert.ToInt32(outputParam.Value) : 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding weekend policy mapping.", ex);
            }
        }

        public async Task<bool> UpdateMappingAsync(int mappingId, WeekendPolicyMapping mapping)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                using SqlCommand cmd = new SqlCommand("usp_UpdateWeekendPolicyMapping", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@MappingId", mappingId);
                cmd.Parameters.AddWithValue("@WeekendPolicyId", mapping.WeekendPolicyId);
                cmd.Parameters.AddWithValue("@DepartmentId", (object?)mapping.DepartmentId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LocationId", (object?)mapping.LocationId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EmployeeId", (object?)mapping.EmployeeId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsDefault", mapping.IsDefault);
                cmd.Parameters.AddWithValue("@EffectiveFrom", mapping.EffectiveFrom);
                cmd.Parameters.AddWithValue("@EffectiveTo", (object?)mapping.EffectiveTo ?? DBNull.Value);

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    int status = reader.GetInt32(0); // Status column from SELECT
                    return status == 1;
                }

                return false; // Shouldn’t happen, but fallback
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in UpdateMappingAsync: {ex.Message}");
                throw new Exception("Error updating weekend policy mapping.", ex);
            }
        }

        public async Task<bool> DeleteMappingAsync(int mappingId)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                using SqlCommand cmd = new SqlCommand("usp_DeleteWeekendPolicyMapping", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@MappingId", mappingId);

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    int status = reader.GetInt32(0); // Read `Status` from SELECT
                    return status == 1;
                }

                return false; // Shouldn't happen
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting weekend policy mapping.", ex);
            }
        }

        public async Task<WeekendPolicyMapping?> GetMappingByIdAsync(int mappingId)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                using SqlCommand cmd = new SqlCommand("usp_GetWeekendPolicyMappingById", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@MappingId", mappingId);
                await conn.OpenAsync();

                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return new WeekendPolicyMapping
                    {
                        MappingId = Convert.ToInt32(reader["MappingId"]),
                        WeekendPolicyId = Convert.ToInt32(reader["WeekendPolicyId"]),
                        DepartmentId = reader["DepartmentId"] as int?,
                        LocationId = reader["LocationId"] as int?,
                        EmployeeId = reader["EmployeeId"] as int?,
                        IsDefault = Convert.ToBoolean(reader["IsDefault"]),
                        EffectiveFrom = Convert.ToDateTime(reader["EffectiveFrom"]),
                        EffectiveTo = reader["EffectiveTo"] as DateTime?
                    };
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching weekend policy mapping by ID.", ex);
            }
        }

        public async Task<IEnumerable<WeekendPolicyMapping>> GetAllMappingsAsync()
        {
            var mappings = new List<WeekendPolicyMapping>();

            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                using SqlCommand cmd = new SqlCommand("usp_GetAllWeekendPolicyMappings", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    mappings.Add(new WeekendPolicyMapping
                    {
                        MappingId = Convert.ToInt32(reader["MappingId"]),
                        WeekendPolicyId = Convert.ToInt32(reader["WeekendPolicyId"]),
                        DepartmentId = reader["DepartmentId"] as int?,
                        LocationId = reader["LocationId"] as int?,
                        EmployeeId = reader["EmployeeId"] as int?,
                        IsDefault = Convert.ToBoolean(reader["IsDefault"]),
                        EffectiveFrom = Convert.ToDateTime(reader["EffectiveFrom"]),
                        EffectiveTo = reader["EffectiveTo"] as DateTime?
                    });
                }

                return mappings;
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching all weekend policy mappings.", ex);
            }
        }

        public async Task<WeekendPolicyMaster?> GetEffectivePolicyAsync(int employeeId, DateTime date)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                using SqlCommand cmd = new SqlCommand("usp_GetEffectiveWeekendPolicy", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@EmployeeId", employeeId);
                cmd.Parameters.AddWithValue("@Date", date);

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return new WeekendPolicyMaster
                    {
                        WeekendPolicyId = Convert.ToInt32(reader["WeekendPolicyId"]),
                        PolicyName = reader["PolicyName"].ToString(),
                        IsFixedWeekend = Convert.ToBoolean(reader["IsFixedWeekend"]),
                        Sunday = Convert.ToBoolean(reader["Sunday"]),
                        Monday = Convert.ToBoolean(reader["Monday"]),
                        Tuesday = Convert.ToBoolean(reader["Tuesday"]),
                        Wednesday = Convert.ToBoolean(reader["Wednesday"]),
                        Thursday = Convert.ToBoolean(reader["Thursday"]),
                        Friday = Convert.ToBoolean(reader["Friday"]),
                        Saturday = Convert.ToBoolean(reader["Saturday"]),
                        AlternateSaturday = Convert.ToBoolean(reader["AlternateSaturday"]),
                        FirstSaturdayOff = Convert.ToBoolean(reader["FirstSaturdayOff"]),
                        SecondSaturdayOff = Convert.ToBoolean(reader["SecondSaturdayOff"]),
                        ThirdSaturdayOff = Convert.ToBoolean(reader["ThirdSaturdayOff"]),
                        FourthSaturdayOff = Convert.ToBoolean(reader["FourthSaturdayOff"]),
                        IsHalfDayWeekend = Convert.ToBoolean(reader["IsHalfDayWeekend"]),
                        HalfDayStartTime = reader["HalfDayStartTime"] as TimeSpan?,
                        HalfDayEndTime = reader["HalfDayEndTime"] as TimeSpan?,
                        IsRotationalWeekend = Convert.ToBoolean(reader["IsRotationalWeekend"]),
                        RotationalRuleJson = reader["RotationalRuleJson"]?.ToString(),
                        AllowOverrideByShift = Convert.ToBoolean(reader["AllowOverrideByShift"]),
                        Remarks = reader["Remarks"]?.ToString(),
                        IsActive = Convert.ToBoolean(reader["IsActive"]),
                        CreatedOn = Convert.ToDateTime(reader["CreatedOn"]),
                        CreatedBy = reader["CreatedBy"].ToString()
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching effective weekend policy.", ex);
            }
        }
        public async Task<IEnumerable<WeekendPolicyMapping>> GetMappingsAsync(int? employeeId, int? departmentId, int? locationId)
        {
            var mappings = new List<WeekendPolicyMapping>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand("usp_GetAllWeekendPolicyMappings", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@EmployeeId", (object)employeeId ?? DBNull.Value);
                    command.Parameters.AddWithValue("@DepartmentId", (object)departmentId ?? DBNull.Value);
                    command.Parameters.AddWithValue("@LocationId", (object)locationId ?? DBNull.Value);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            mappings.Add(new WeekendPolicyMapping
                            {
                                MappingId = reader.GetInt32(reader.GetOrdinal("MappingId")),
                                WeekendPolicyId = reader.GetInt32(reader.GetOrdinal("WeekendPolicyId")),
                                DepartmentId = reader.IsDBNull(reader.GetOrdinal("DepartmentId")) ? null : reader.GetInt32(reader.GetOrdinal("DepartmentId")),
                                LocationId = reader.IsDBNull(reader.GetOrdinal("LocationId")) ? null : reader.GetInt32(reader.GetOrdinal("LocationId")),
                                EmployeeId = reader.IsDBNull(reader.GetOrdinal("EmployeeId")) ? null : reader.GetInt32(reader.GetOrdinal("EmployeeId")),
                                IsDefault = reader.GetBoolean(reader.GetOrdinal("IsDefault")),
                                EffectiveFrom = reader.GetDateTime(reader.GetOrdinal("EffectiveFrom")),
                                EffectiveTo = reader.IsDBNull(reader.GetOrdinal("EffectiveTo")) ? null : reader.GetDateTime(reader.GetOrdinal("EffectiveTo"))
                            });
                        }
                    }
                }
            }

            return mappings;
        }

    }
}
