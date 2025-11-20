using HIT.Common.DTOs.PF;
using HIT.DAL.Interfaces;
using HIT.DAL.Models.ESI;
using System.Text;

public class PFFileGenerator
{
    private readonly IEmployeeRepository _employeeRepository;

    public PFFileGenerator(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    // Map transactions to PFRecords
    public async Task<List<PFRecord>> MapTransactionsToPFRecordsAsync(
        List<GetPFTransactionResponse> transactions, int companyId)
    {
        var records = new List<PFRecord>();

        foreach (var t in transactions)
        {
            var employee = await _employeeRepository.GetEmployeeByIdAsync(t.EmployeeId, companyId);

            records.Add(new PFRecord
            {
                EmployeeId = t.EmployeeId,
                Name = employee?.FullName ?? "Unknown",
                TotalWage = t.WageConsidered,
                Basic = t.WageConsidered,
                DA = 0,
                OtherComponents = 0,
                EmployeePF = t.EmployeeContribution,
                EmployerPF = t.EmployerContribution,
                Other1 = 0,
                Other2 = 0
            });
        }

        return records;
    }

    // Generate PF file as string (in-memory)
    public async Task<byte[]> GeneratePFFileBytesAsync(List<PFRecord> records)
    {
        if (records == null || !records.Any())
            throw new ArgumentException("No PF records provided.");

        var sb = new StringBuilder();

        foreach (var r in records)
        {
            sb.AppendLine($"{r.EmployeeId}#~#{r.Name}#~#{r.TotalWage}#~#{r.Basic}#~#{r.DA}#~#{r.OtherComponents}#~#{r.EmployeePF}#~#{r.EmployerPF}#~#{r.Other1}#~#{r.Other2}");
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    // Optional: still support writing to disk
    public async Task<string> GeneratePFFileAsync(List<PFRecord> records, string outputPath)
    {
        var bytes = await GeneratePFFileBytesAsync(records);
        await File.WriteAllBytesAsync(outputPath, bytes);
        return outputPath;
    }
}
