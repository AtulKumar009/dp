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
using Microsoft.Identity.Client;
using System.Runtime.CompilerServices;

namespace HIT.DAL.Repositories.Attendance
{
    public class WeekendPolicyMasterRepository : IWeekendPolicyMasterRepository
    {
        private readonly string _connectionString;

        public WeekendPolicyMasterRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<int> CreateAsync(WeekendPolicyMaster model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("usp_InsertOrUpdateWeekendPolicy", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@PolicyName", model.PolicyName);
                    cmd.Parameters.AddWithValue("@IsFixedWeekend", model.IsFixedWeekend);
                    cmd.Parameters.AddWithValue("@Sunday", model.Sunday);
                    cmd.Parameters.AddWithValue("@Monday", model.Monday);
                    cmd.Parameters.AddWithValue("@Tuesday", model.Tuesday);
                    cmd.Parameters.AddWithValue("@Wednesday", model.Wednesday);
                    cmd.Parameters.AddWithValue("@Thursday", model.Thursday);
                    cmd.Parameters.AddWithValue("@Friday", model.Friday);
                    cmd.Parameters.AddWithValue("@Saturday", model.Saturday);
                    cmd.Parameters.AddWithValue("@WeekendPolicyId", model.WeekendPolicyId == 0 ? (object)DBNull.Value : model.WeekendPolicyId);
                    cmd.Parameters.AddWithValue("@IsActive", model.IsActive);

                    cmd.Parameters.AddWithValue("@AlternateSaturday", model.AlternateSaturday);
                    cmd.Parameters.AddWithValue("@FirstSaturdayOff", model.FirstSaturdayOff);
                    cmd.Parameters.AddWithValue("@SecondSaturdayOff", model.SecondSaturdayOff);
                    cmd.Parameters.AddWithValue("@ThirdSaturdayOff", model.ThirdSaturdayOff);
                    cmd.Parameters.AddWithValue("@FourthSaturdayOff", model.FourthSaturdayOff);

                    cmd.Parameters.AddWithValue("@IsHalfDayWeekend", model.IsHalfDayWeekend);
                    cmd.Parameters.AddWithValue("@HalfDayStartTime", (object?)model.HalfDayStartTime ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@HalfDayEndTime", (object?)model.HalfDayEndTime ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@IsRotationalWeekend", model.IsRotationalWeekend);
                    cmd.Parameters.AddWithValue("@RotationalRuleJson", (object?)model.RotationalRuleJson ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@AllowOverrideByShift", model.AllowOverrideByShift);
                    cmd.Parameters.AddWithValue("@Remarks", (object?)model.Remarks ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CreatedOn", model.CreatedOn);
                    cmd.Parameters.AddWithValue("@CreatedBy", model.CreatedBy);

                    var outputId = new SqlParameter("@NewWeekendPolicyId", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outputId);

                    await conn.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                    return (int)outputId.Value;
                }
            }
            catch (Exception ex)
            {
                // log error here if needed
                throw new Exception("Error while inserting Weekend Policy Master", ex);
            }
        }

        public async Task<bool> UpdateAsync(WeekendPolicyMaster model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("usp_UpdateWeekendPolicyMaster", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@WeekendPolicyId", model.WeekendPolicyId);
                    cmd.Parameters.AddWithValue("@PolicyName", model.PolicyName);
                    cmd.Parameters.AddWithValue("@IsFixedWeekend", model.IsFixedWeekend);
                    cmd.Parameters.AddWithValue("@Sunday", model.Sunday);
                    cmd.Parameters.AddWithValue("@Monday", model.Monday);
                    cmd.Parameters.AddWithValue("@Tuesday", model.Tuesday);
                    cmd.Parameters.AddWithValue("@Wednesday", model.Wednesday);
                    cmd.Parameters.AddWithValue("@Thursday", model.Thursday);
                    cmd.Parameters.AddWithValue("@Friday", model.Friday);
                    cmd.Parameters.AddWithValue("@Saturday", model.Saturday);

                    cmd.Parameters.AddWithValue("@AlternateSaturday", model.AlternateSaturday);
                    cmd.Parameters.AddWithValue("@FirstSaturdayOff", model.FirstSaturdayOff);
                    cmd.Parameters.AddWithValue("@SecondSaturdayOff", model.SecondSaturdayOff);
                    cmd.Parameters.AddWithValue("@ThirdSaturdayOff", model.ThirdSaturdayOff);
                    cmd.Parameters.AddWithValue("@FourthSaturdayOff", model.FourthSaturdayOff);

                    cmd.Parameters.AddWithValue("@IsHalfDayWeekend", model.IsHalfDayWeekend);
                    cmd.Parameters.AddWithValue("@HalfDayStartTime", (object?)model.HalfDayStartTime ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@HalfDayEndTime", (object?)model.HalfDayEndTime ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@IsRotationalWeekend", model.IsRotationalWeekend);
                    cmd.Parameters.AddWithValue("@RotationalRuleJson", (object?)model.RotationalRuleJson ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@AllowOverrideByShift", model.AllowOverrideByShift);
                    cmd.Parameters.AddWithValue("@Remarks", (object?)model.Remarks ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IsActive", model.IsActive);

                    await conn.OpenAsync();
                    var rowsAffected = await cmd.ExecuteNonQueryAsync();

                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error while updating Weekend Policy Master", ex);
            }
        }

        public async Task<bool> DeleteAsync(int policyId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("usp_DeleteWeekendPolicyMaster", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@WeekendPolicyId", policyId);

                    await conn.OpenAsync();
                    var rowsAffected = await cmd.ExecuteNonQueryAsync();

                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error while deleting Weekend Policy Master", ex);
            }
        }

        public async Task<WeekendPolicyMaster> GetByIdAsync(int policyId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("usp_GetWeekendPolicyMasterById", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@WeekendPolicyId", policyId);

                    await conn.OpenAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return MapReaderToModel(reader);
                        }
                    }

                    return null;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error while fetching Weekend Policy Master by ID", ex);
            }
        }

        public async Task<List<WeekendPolicyMaster>> GetAllAsync()
        {
            var list = new List<WeekendPolicyMaster>();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand("usp_GetAllWeekendPolicies", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    await conn.OpenAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            list.Add(MapReaderToModel(reader));
                        }
                    }

                    return list;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error while fetching all Weekend Policies", ex);
            }
        }

        private WeekendPolicyMaster MapReaderToModel(SqlDataReader reader)
        {
            return new WeekendPolicyMaster
            {
                WeekendPolicyId = reader["WeekendPolicyId"] != DBNull.Value ? Convert.ToInt32(reader["WeekendPolicyId"]) : 0,
                PolicyName = reader["PolicyName"]?.ToString(),
                IsFixedWeekend = reader["IsFixedWeekend"] != DBNull.Value && Convert.ToBoolean(reader["IsFixedWeekend"]),
                Sunday = reader["Sunday"] != DBNull.Value && Convert.ToBoolean(reader["Sunday"]),
                Monday = reader["Monday"] != DBNull.Value && Convert.ToBoolean(reader["Monday"]),
                Tuesday = reader["Tuesday"] != DBNull.Value && Convert.ToBoolean(reader["Tuesday"]),
                Wednesday = reader["Wednesday"] != DBNull.Value && Convert.ToBoolean(reader["Wednesday"]),
                Thursday = reader["Thursday"] != DBNull.Value && Convert.ToBoolean(reader["Thursday"]),
                Friday = reader["Friday"] != DBNull.Value && Convert.ToBoolean(reader["Friday"]),
                Saturday = reader["Saturday"] != DBNull.Value && Convert.ToBoolean(reader["Saturday"]),
                AlternateSaturday = reader["AlternateSaturday"] != DBNull.Value && Convert.ToBoolean(reader["AlternateSaturday"]),
                FirstSaturdayOff = reader["FirstSaturdayOff"] != DBNull.Value && Convert.ToBoolean(reader["FirstSaturdayOff"]),
                SecondSaturdayOff = reader["SecondSaturdayOff"] != DBNull.Value && Convert.ToBoolean(reader["SecondSaturdayOff"]),
                ThirdSaturdayOff = reader["ThirdSaturdayOff"] != DBNull.Value && Convert.ToBoolean(reader["ThirdSaturdayOff"]),
                FourthSaturdayOff = reader["FourthSaturdayOff"] != DBNull.Value && Convert.ToBoolean(reader["FourthSaturdayOff"]),
                IsHalfDayWeekend = reader["IsHalfDayWeekend"] != DBNull.Value && Convert.ToBoolean(reader["IsHalfDayWeekend"]),
                HalfDayStartTime = reader["HalfDayStartTime"] != DBNull.Value ? (TimeSpan?)reader["HalfDayStartTime"] : null,
                HalfDayEndTime = reader["HalfDayEndTime"] != DBNull.Value ? (TimeSpan?)reader["HalfDayEndTime"] : null,
                IsRotationalWeekend = reader["IsRotationalWeekend"] != DBNull.Value && Convert.ToBoolean(reader["IsRotationalWeekend"]),
                RotationalRuleJson = reader["RotationalRuleJson"]?.ToString(),
                AllowOverrideByShift = reader["AllowOverrideByShift"] != DBNull.Value && Convert.ToBoolean(reader["AllowOverrideByShift"]),
                Remarks = reader["Remarks"]?.ToString(),
                IsActive = reader["IsActive"] != DBNull.Value && Convert.ToBoolean(reader["IsActive"]),
                CreatedOn = reader["CreatedOn"] != DBNull.Value ? Convert.ToDateTime(reader["CreatedOn"]) : DateTime.MinValue,
                CreatedBy = reader["CreatedBy"]?.ToString()
            };
        }
    }
}
