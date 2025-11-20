using Dapper;
using HIT.DAL.db;
using HIT.DAL.Interfaces.EmployeeSalarySlip;
using HIT.DAL.Models;
using HIT.DAL.Models.Bank_Details;
using HIT.DAL.Models.Employee_Salary_Slip;
using HIT.DAL.Models.EmployeeEntity;
using HIT.DAL.Models.Salary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.EmployeeSalarySlip
{
    public class EmployeeSalarySlipRepository : IEmployeeSalarySlipRepository
    {
        public async Task<IEnumerable<EmployeeSalarySlipModel>> GetEmployeeSalarySlipsAsync(int employeeId, DateTime monthYear)
        {
            try
            {
                using var connection = DbContextHelper.GetConnection();

                var parameters = new DynamicParameters();
                parameters.Add("@EmployeeId", employeeId);
                parameters.Add("@MonthYear", monthYear); 

                var sql = @"
  SELECT 
    s.SalaryId AS EmployeeSalarySlipId, 
    e.Id AS Id, 
    e.EmployeeCode,
    e.FullName,
    e.DateOfJoining,
    e.WorkEmail,

  d.Id AS Id,
    d.Name ,
   

  wl.Id AS Id,
    wl.Name ,

    b.BankDetailId,
    b.BankName,
    b.AccountNumber,
    b.AccountHolderName,

    s.SalaryId,
    s.EmployeeId,
    s.BasicSalary,
    s.HRA,
s.FixedAllowance,
    s.Bonus,
    s.Arrears,
    s.OvertimeHours,
    s.OvertimeRate,
    s.OvertimeAmount,
    s.LeaveEncashment,
    s.SpecialAllowance,
    s.PFEmployee,
    s.ESICEmployee,
    s.ProfessionalTax,
    s.TDS,
    s.LoanRepayment,
    s.OtherDeductions,
    s.GrossEarnings AS Earnings,
    s.ConveyanceAllowance,
    
    s.OtherDeductions + s.PFEmployee + s.ESICEmployee + s.ProfessionalTax + s.TDS + s.LoanRepayment AS Deductions,
    s.NetSalary AS NetPay,
    s.TotalWorkingDays,
    s.PaymentDate,

    FORMAT(@MonthYear, 'MMMM yyyy') AS PayPeriod,
    @MonthYear AS PayDate
FROM Employees e
LEFT JOIN Departments d ON e.DepartmentId = d.Id
LEFT JOIN WorkLocations wl ON e.WorkLocationId = wl.Id
LEFT JOIN BankDetails b ON b.EmployeeId = e.Id
INNER JOIN SalaryDetails s ON e.Id = s.EmployeeId
WHERE e.Id = @EmployeeId
  AND s.Month = MONTH(@MonthYear)
  AND s.Year = YEAR(@MonthYear);";

                var salarySlipDict = new Dictionary<int, EmployeeSalarySlipModel>();
                var result = await connection.QueryAsync<
                    EmployeeSalarySlipModel,
                    EmployeeSalarySlipModel.Employee,
                    EmployeeSalarySlipModel.Departments,
                    EmployeeSalarySlipModel.WorkLocation,
                    EmployeeSalarySlipModel.BankDetails,
                    EmployeeSalarySlipModel.SalaryDetails,
                    EmployeeSalarySlipModel>(
                    sql,
                    (slip, employee, department, workLocation, bankDetail, salaryDetail) =>
                    {
                        if (!salarySlipDict.TryGetValue(slip.EmployeeSalarySlipId, out var currentSlip))
                        {
                            currentSlip = slip;
                            currentSlip.Employees = new List<EmployeeSalarySlipModel.Employee>();
                            currentSlip.Department = new List<EmployeeSalarySlipModel.Departments>();
                            currentSlip.WorkLocations = new List<EmployeeSalarySlipModel.WorkLocation>();
                            currentSlip.BankDetail = new List<EmployeeSalarySlipModel.BankDetails>();
                            currentSlip.SalaryDetail = new List<EmployeeSalarySlipModel.SalaryDetails>();

                            salarySlipDict.Add(currentSlip.EmployeeSalarySlipId, currentSlip);
                        }

                        if (employee != null && !currentSlip.Employees.Any(e => e.Id == employee.Id))
                            currentSlip.Employees.Add(employee);

                        if (department != null && !currentSlip.Department.Any(d => d.Id == department.Id))
                            currentSlip.Department.Add(department);

                        if (workLocation != null && !currentSlip.WorkLocations.Any(w => w.Id == workLocation.Id))
                            currentSlip.WorkLocations.Add(workLocation);

                        if (bankDetail != null && !currentSlip.BankDetail.Any(b => b.BankDetailId == bankDetail.BankDetailId))
                            currentSlip.BankDetail.Add(bankDetail);

                        if (salaryDetail != null && !currentSlip.SalaryDetail.Any(s => s.SalaryId == salaryDetail.SalaryId))
                            currentSlip.SalaryDetail.Add(salaryDetail);

                        return currentSlip;
                    },
                    parameters,
                    splitOn: "Id,Id,Id,BankDetailId,SalaryId"
                );



                return result.Distinct().ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error while fetching employee salary slips", ex);
            }
        }
    }
}
