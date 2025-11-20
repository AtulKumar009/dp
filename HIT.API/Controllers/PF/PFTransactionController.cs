using HIT.BLL.Interfaces.PF;
using HIT.Common.DTOs.PF;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Net;
using System.Threading.Tasks;

namespace HIT.API.Controllers.PF
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Ensure secured
    public class PFTransactionController : ControllerBase
    {
        private readonly IPFTransactionService _transactionService;

        public PFTransactionController(IPFTransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        /// <summary>
        /// Create new PF Transaction
        /// </summary>
        [HttpPost("create")]
        [ProducesResponseType(typeof(PFTransactionResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreatePfTransaction([FromBody] PFTransactionRequest request)
        {
            try
            {
                var result = await _transactionService.CreatePfTransactionAsync(request);
                return StatusCode(StatusCodes.Status201Created, new
                {
                    message = "PF Transaction created successfully.",
                    data = result
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return StatusCode(StatusCodes.Status409Conflict, new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Internal server error", detail = ex.Message });
            }
        }

        /// <summary>
        /// Update existing PF Transaction
        /// </summary>
        [HttpPatch("update")]
        [ProducesResponseType(typeof(updatePFTransactionResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdatePfTransaction([FromBody] UpdatePFTransactionRequest request)
        {
            try
            {
                var result = await _transactionService.UpdatePFTransactionAsync(request);
                return Ok(new
                {
                    message = "PF Transaction updated successfully.",
                    data = result
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Internal server error", detail = ex.Message });
            }
        }

        /// <summary>
        /// Get PF Transaction by Id
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(GetPFTransactionResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPfTransactionById(int id)
        {
            try
            {
                var result = await _transactionService.GetPfTransactionByIdAsync(id);
                if (result == null)
                    return NotFound(new { message = $"PF Transaction with ID {id} not found." });

                return Ok(new
                {
                    message = "PF Transaction fetched successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Internal server error", detail = ex.Message });
            }
        }

        /// <summary>
        /// Get all PF Transactions for current company
        /// </summary>
        [HttpGet("all")]
        [ProducesResponseType(typeof(GetPFTransactionResponse[]), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllPfTransactions()
        {
            try
            {
                var result = await _transactionService.GetAllPFTransactionsAsync();
                return Ok(new
                {
                    message = "PF Transactions fetched successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Internal server error", detail = ex.Message });
            }
        }
        [HttpGet("generate-file")]
        public async Task<IActionResult> GeneratePFSubmissionFile([FromQuery] DateTime payrollMonth)
        {
            try
            {
                // ✅ Get bytes only (in-memory)
                var fileBytes = await _transactionService.GeneratePFSubmissionFileAsync(payrollMonth);

                // ✅ Return as downloadable file
                string fileName = $"PFSubmission_{payrollMonth:yyyyMM}.txt";
                return File(fileBytes, "text/plain", fileName);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Internal server error", detail = ex.Message });
            }
        }
    }
}
