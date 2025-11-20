using HIT.BLL.Interfaces.EmployeeSalarySlip;
using HIT.Common.DTOs.EmployeeSalarySlip;
using HIT.DAL.Interfaces.EmployeeSalarySlip;
using HIT.DAL.Models.Employee_Salary_Slip;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.BLL.Services.EmployeeSalarySlip
{
    public class EmployeeSalarySlipservice : IEmployeeSalarySlipservice
    {
        private readonly IEmployeeSalarySlipRepository _employeeSalarySlipRepository;

        public EmployeeSalarySlipservice(IEmployeeSalarySlipRepository employeeSalarySlipRepository)
        {
            _employeeSalarySlipRepository = employeeSalarySlipRepository;
        }

        public async Task<IEnumerable<EmployeeSalarySlipResponse>> GetEmployeeSalarySlipsAsync(int employeeId, DateTime monthYear)
        {
            // call repository
            var salarySlips = await _employeeSalarySlipRepository.GetEmployeeSalarySlipsAsync(employeeId, monthYear);

            // map to response DTO
            var response = salarySlips.Select(ess => new EmployeeSalarySlipResponse
            {
                EmployeeSalarySlipId = ess.EmployeeSalarySlipId,
                PayPeriod = ess.PayPeriod,
                PayDate = ess.PayDate,

                // Employee Info
                EmployeeId = ess.Employees.FirstOrDefault()?.Id ?? 0,
                EmployeeCode = ess.Employees.FirstOrDefault()?.EmployeeCode,
                FullName = ess.Employees.FirstOrDefault()?.FullName,
                DateOfJoining = ess.Employees.FirstOrDefault()?.DateOfJoining ?? DateTime.MinValue,
                WorkEmail = ess.Employees.FirstOrDefault()?.WorkEmail,

                // Department
                DepartmentId = ess.Department.FirstOrDefault()?.Id ?? 0,
                DepartmentName = ess.Department.FirstOrDefault()?.Name,

                // Work Location
                WorkLocationId = ess.WorkLocations.FirstOrDefault()?.Id ?? 0,
                WorkLocationName = ess.WorkLocations.FirstOrDefault()?.Name,

                // Bank Info
                BankDetailId = ess.BankDetail.FirstOrDefault()?.BankDetailId ?? 0,
                BankName = ess.BankDetail.FirstOrDefault()?.BankName,
                AccountNumber = ess.BankDetail.FirstOrDefault()?.AccountNumber,
                AccountHolderName = ess.BankDetail.FirstOrDefault()?.AccountHolderName,

                // Salary Info
                SalaryId = ess.SalaryDetail.FirstOrDefault()?.SalaryId ?? 0,
                HRA = ess.SalaryDetail.FirstOrDefault()?.HRA ?? 0,
                BasicSalary = ess.SalaryDetail.FirstOrDefault()?.BasicSalary ?? 0,
                FixedAllowance = ess.SalaryDetail.FirstOrDefault()?.FixedAllowance ?? 0,
                Bonus = ess.SalaryDetail.FirstOrDefault()?.Bonus ?? 0,
                Arrears = ess.SalaryDetail.FirstOrDefault()?.Arrears ?? 0,
                OvertimeHours = ess.SalaryDetail.FirstOrDefault()?.OvertimeHours ?? 0,
                OvertimeRate = ess.SalaryDetail.FirstOrDefault()?.OvertimeRate ?? 0,
                OvertimeAmount = ess.SalaryDetail.FirstOrDefault()?.OvertimeAmount ?? 0,
                LeaveEncashment = ess.SalaryDetail.FirstOrDefault()?.LeaveEncashment ?? 0,
                SpecialAllowance = ess.SalaryDetail.FirstOrDefault()?.SpecialAllowance ?? 0,
                Earnings = ess.SalaryDetail.FirstOrDefault()?.Earnings ?? 0,
                ConveyanceAllowance = ess.SalaryDetail.FirstOrDefault()?.ConveyanceAllowance ?? 0,
              //  OtherAllowances = ess.SalaryDetail.FirstOrDefault()?.OtherAllowances ?? 0,
                Deductions = ess.SalaryDetail.FirstOrDefault()?.Deductions ?? 0,
                NetPay = ess.SalaryDetail.FirstOrDefault()?.NetPay ?? 0,
                TotalWorkingDays = ess.SalaryDetail.FirstOrDefault()?.TotalWorkingDays ?? 0,
                PaymentDate = ess.SalaryDetail.FirstOrDefault()?.PaymentDate
            });

            return response;
        }
    }
}
