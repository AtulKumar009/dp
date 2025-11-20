using HIT.DAL.Models.Policy.Compliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Policy.AttendancePolicy
{
    public interface IOTCalculationRepository
    {
        Task<int> CreateOTCalculationRepositoryAsync(OTCalculation model);
        Task<OTCalculation?> GetOTCalculationByIdAsync(int otCalculationId, int companyId);
        Task<IEnumerable<OTCalculation>> GetAllOTCalculationsByCompanyAsync(int companyId);
        Task<List<OTCalculation>> GetAllOTCalculationsAsync(int companyId);
        Task<IEnumerable<OTCalculation>> GetOTCalculationsByEmployeeAndMonthAsync(int employeeId, int month, int year, int companyId);
        Task<OTCalculation?> GetOTCalculationByAttendanceIdAsync(int attendanceRecordId, int companyId);
        Task<OTCalculation?> GetByAttendanceRecordIdAsync(int attendanceRecordId, int companyId);
        Task<bool> UpdateOTCalculationAsync(OTCalculation model);

        Task<OTCalculation?> GetOTByEmployeeAndDateAsync(int employeeId, DateTime date, int attendanceRecordId, int companyId);







    }
}
