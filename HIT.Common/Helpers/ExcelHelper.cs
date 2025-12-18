using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;

namespace HIT.Common.Helpers
{
    public static class ExcelHelper
    {
        public static byte[] ExportToExcel<T>(List<T> data, string sheetName = "Sheet1")
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add(sheetName);

            var props = typeof(T).GetProperties();

            // 🧾 Write header
            for (int i = 0; i < props.Length; i++)
                worksheet.Cell(1, i + 1).Value = props[i].Name;

            // 🧾 Write data
            for (int i = 0; i < data.Count; i++)
            {
                for (int j = 0; j < props.Length; j++)
                {
                    var value = props[j].GetValue(data[i]);

                    // ✨ Handle List<string> conversion
                    if (value is IEnumerable<string> list)
                        worksheet.Cell(i + 2, j + 1).Value = string.Join(", ", list);
                    else
                        worksheet.Cell(i + 2, j + 1).Value = value?.ToString();
                }
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public static List<T> ImportFromExcel<T>(Stream fileStream, string[] ignoreProperties = null) where T : new()
        {
            var list = new List<T>();
            ignoreProperties ??= Array.Empty<string>();

            using var workbook = new XLWorkbook(fileStream);
            var worksheet = workbook.Worksheet(1);

            var props = typeof(T).GetProperties();
            var headers = worksheet.Row(1).Cells().Select(c => c.GetValue<string>()?.Trim() ?? "").ToList();

            Console.WriteLine($"[DEBUG] Excel headers: {string.Join(", ", headers)}");

            foreach (var row in worksheet.RowsUsed().Skip(1))
            {
                var item = new T();
                bool rowHasError = false;

                Console.WriteLine($"\n[DEBUG] Processing Row {row.RowNumber()}");

                for (int i = 0; i < headers.Count; i++)
                {
                    var prop = props.FirstOrDefault(p => p.Name.Equals(headers[i], StringComparison.OrdinalIgnoreCase));
                    var cellValue = row.Cell(i + 1).GetValue<string>()?.Trim() ?? "";

                    Console.WriteLine($"[DEBUG] Row={row.RowNumber()}, Col={i + 1}, Header={headers[i]}, RawValue='{cellValue}'");

                    if (prop == null || ignoreProperties.Contains(prop.Name))
                        continue;

                    try
                    {
                        if (prop.PropertyType == typeof(List<string>))
                        {
                            var listValue = cellValue.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
                            prop.SetValue(item, listValue);
                        }
                        else if (prop.PropertyType == typeof(TimeSpan) || prop.PropertyType == typeof(TimeSpan?))
                        {
                            if (string.IsNullOrWhiteSpace(cellValue))
                            {
                                prop.SetValue(item, prop.PropertyType == typeof(TimeSpan?) ? null : throw new Exception("Non-nullable TimeSpan cannot be empty."));
                            }
                            else if (TimeSpan.TryParse(cellValue, out var ts))
                            {
                                prop.SetValue(item, ts);
                            }
                            else
                            {
                                throw new Exception($"Invalid TimeSpan format for value '{cellValue}'");
                            }
                        }
                        else if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?))
                        {
                            if (string.IsNullOrWhiteSpace(cellValue))
                            {
                                prop.SetValue(item, prop.PropertyType == typeof(DateTime?) ? null : throw new Exception("Non-nullable DateTime cannot be empty."));
                            }
                            else
                            {
                                var dateFormats = new[]
  {
    // Slash formats (US / mixed)
    "M/d/yyyy",
    "MM/dd/yyyy",
    "dd/MM/yyyy",
    "M/d/yyyy h:mm tt",
    "MM/dd/yyyy h:mm tt",
    "M/d/yyyy h:mm:ss tt",
    "MM/dd/yyyy h:mm:ss tt",

    // Hyphen formats (India / Excel exports)
    "d-M-yyyy",
    "dd-MM-yyyy",

    // 🔥 Hyphen + AM/PM (THIS WAS MISSING)
    "d-M-yyyy h:mm tt",
    "dd-MM-yyyy h:mm tt",
    "d-M-yyyy h:mm:ss tt",
    "dd-MM-yyyy h:mm:ss tt",

    // Hyphen + 24-hour
    "d-M-yyyy HH:mm",
    "dd-MM-yyyy HH:mm",
    "d-M-yyyy HH:mm:ss",
    "dd-MM-yyyy HH:mm:ss",

    // ISO formats
    "yyyy-MM-dd",
    "yyyy-MM-dd HH:mm",
    "yyyy-MM-dd HH:mm:ss"
};

                                if (DateTime.TryParseExact(cellValue, dateFormats, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out var dt) ||
                                    DateTime.TryParse(cellValue, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out dt))
                                {
                                    prop.SetValue(item, dt);
                                }
                                else
                                {
                                    throw new Exception($"Invalid DateTime format: '{cellValue}'");
                                }
                            }
                        }
                        else
                        {
                            var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                            var convertedValue = string.IsNullOrWhiteSpace(cellValue) && targetType != typeof(string)
                                ? null
                                : Convert.ChangeType(cellValue, targetType);
                            prop.SetValue(item, convertedValue);
                        }
                    }
                    catch (Exception ex)
                    {
                        rowHasError = true;
                        Console.WriteLine($"[ERROR] Row {row.RowNumber()}, Column {headers[i]}: {ex.Message}");
                    }
                }

                if (!rowHasError)
                {
                    list.Add(item);
                    Console.WriteLine($"[DEBUG] Finished Row {row.RowNumber()} successfully");
                }
                else
                {
                    Console.WriteLine($"[WARNING] Skipped Row {row.RowNumber()} due to errors");
                }
            }

            Console.WriteLine($"[DEBUG] Total valid rows imported: {list.Count}");
            return list;
        }


    }
}
