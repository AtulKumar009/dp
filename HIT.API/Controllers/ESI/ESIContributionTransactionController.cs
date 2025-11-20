using HIT.BLL.Interfaces.ESI;
using HIT.Common.DTOs.ESI;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace HIT.API.Controllers.ESI
{
    [ApiController]
    [Route("api/[controller]")]
    public class ESIContributionTransactionController : ControllerBase
    {
        private readonly IESIContributionTransactionService _esiTransactionService;

        public ESIContributionTransactionController(IESIContributionTransactionService esiTransactionService)
        {
            _esiTransactionService = esiTransactionService;
        }

        // ✅ Get all transactions
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var transactions = await _esiTransactionService.GetAllESIContributionTransactionsAsync();
                return Ok(new
                {
                    Status = true,
                    Message = "ESI Contribution transactions retrieved successfully.",
                    Data = transactions
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = false,
                    Message = $"Error retrieving ESI contributions: {ex.Message}"
                });
            }
        }

        // ✅ Get by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var transaction = await _esiTransactionService.GetESIContributionTransactionsByIDAsync(id);
                if (transaction == null)
                    return NotFound(new { Status = false, Message = "ESI Contribution transaction not found." });

                return Ok(new { Status = true, Message = "Transaction retrieved successfully.", Data = transaction });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = false, Message = $"Error retrieving transaction: {ex.Message}" });
            }
        }

        // ✅ Create new transaction
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ESIContributionTransactionRequest request)
        {
            if (request == null)
                return BadRequest(new { Status = false, Message = "Invalid request data." });

            try
            {
                var createdTransaction = await _esiTransactionService.CreateESIContributionTransactionsAsync(request);

                return Ok(new
                {
                    Status = true,
                    Message = "ESI Contribution transaction created successfully.",
                    Data = createdTransaction
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Status = false, Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = false, Message = $"Error creating transaction: {ex.Message}" });
            }
        }

        // ✅ Export ESI Excel
        [HttpGet("export")]
        public async Task<IActionResult> ExportESIStatement([FromQuery] int month, [FromQuery] int year)
        {
            try
            {
                var fileBytes = await _esiTransactionService.ExportESIStatementExcelAsync(month, year);

                if (fileBytes == null || fileBytes.Length == 0)
                    return NotFound(new { Status = false, Message = "No ESI contributions found for the selected month/year." });

                var fileName = $"ESI_Statement_{month}_{year}.xlsx";
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = false, Message = $"Error exporting ESI statement: {ex.Message}" });
            }
        }
    }
}
