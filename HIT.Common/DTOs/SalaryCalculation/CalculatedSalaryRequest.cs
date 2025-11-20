using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.SalaryCalculation
{
    public class CalculatedSalaryRequest
    {
        // Employee Info
        public int EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }

        // Salary Period
        public int Month { get; set; }
        public int Year { get; set; }
    }
}
