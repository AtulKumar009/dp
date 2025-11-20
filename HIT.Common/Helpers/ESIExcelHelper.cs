using ClosedXML.Excel;
using HIT.Common.DTOs.ESI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace HIT.Common.Helpers
{
    public static class ESIExcelHelper
    {
        public static byte[] ExportESIStatementToExcel(List<ESIContributionReportDTO> data, int month, int year)
        {
            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("ESI Statement");

            // 1️⃣ DigiCode Title
            ws.Cell(1, 1).Value = "DigiCode";
            ws.Range(1, 1, 1, 12).Merge().Style.Font.SetBold().Font.FontSize = 16;

            ws.Cell(3, 1).Value = $"ESI Statement For the Month Of {new DateTime(year, month, 1):MMM-yyyy}";
            ws.Range(3, 1, 3, 12).Merge().Style.Font.SetBold().Font.FontSize = 14;

            // 2️⃣ Headers
            string[] headers = { "SrNo", "Paycode", "EmpName", "Department", "ESI No", "Pay Days", "ESI Wages", "Employee Amt", "Employer Amt", "Total" };
            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cell(5, i + 1).Value = headers[i];
                ws.Cell(5, i + 1).Style.Font.SetBold();
                ws.Cell(5, i + 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                ws.Cell(5, i + 1).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            }

            // 3️⃣ Data Rows
            int row = 6;
            int srNo = 1;
            foreach (var item in data)
            {
                ws.Cell(row, 1).Value = srNo++;
                ws.Cell(row, 2).Value = item.PayCode;
                ws.Cell(row, 3).Value = item.EmployeeName;
                ws.Cell(row, 4).Value = item.Department;
                ws.Cell(row, 5).Value = item.ESINumber;       // Column for ESI No
                ws.Cell(row, 6).Value = item.PayDays;
                ws.Cell(row, 7).Value = item.ESIWages;
                ws.Cell(row, 8).Value = item.EmployeeContribution;
                ws.Cell(row, 9).Value = item.EmployerContribution;
                ws.Cell(row, 10).Value = item.TotalContribution; // Adjusted column index
                row++;
            }

            // 4️⃣ Totals Row
            ws.Cell(row, 6).Value = "Total"; // Keep in PayDays column
            ws.Cell(row, 6).Style.Font.SetBold();
            ws.Cell(row, 7).FormulaA1 = $"=SUM(G6:G{row - 1})"; // PayDays
            ws.Cell(row, 8).FormulaA1 = $"=SUM(H6:H{row - 1})"; // ESI Wages
            ws.Cell(row, 9).FormulaA1 = $"=SUM(I6:I{row - 1})"; // Employee Amt
            ws.Cell(row, 10).FormulaA1 = $"=SUM(J6:J{row - 1})"; // Employer Amt
            ws.Cell(row, 11).FormulaA1 = $"=SUM(K6:K{row - 1})"; // Total

            // 4️⃣ Totals Row
            ws.Cell(row, 6).Value = "Total";
            ws.Cell(row, 6).Style.Font.SetBold();
            ws.Cell(row, 7).FormulaA1 = $"=SUM(G6:G{row - 1})";
            ws.Cell(row, 8).FormulaA1 = $"=SUM(H6:H{row - 1})";
            ws.Cell(row, 9).FormulaA1 = $"=SUM(I6:I{row - 1})";
            ws.Cell(row, 10).FormulaA1 = $"=SUM(J6:J{row - 1})";
            ws.Cell(row, 11).FormulaA1 = $"=SUM(K6:K{row - 1})";

            // 5️⃣ Formatting Columns
            ws.Columns().AdjustToContents();
            ws.Column(7).Style.NumberFormat.Format = "#0.0"; // Pay Days can have decimal
            ws.Column(8).Style.NumberFormat.Format = "#,##0";
            ws.Column(9).Style.NumberFormat.Format = "#,##0";
            ws.Column(10).Style.NumberFormat.Format = "#,##0";
            ws.Column(11).Style.NumberFormat.Format = "#,##0";

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}
