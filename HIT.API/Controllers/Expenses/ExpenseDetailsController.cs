using HIT.BLL.Interfaces.Expenses;
using HIT.Common.DTOs.Expenses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.API.Controllers.Expenses
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExpenseDetailsController : ControllerBase
    {
        private readonly IExpenseDetailsService _expenseDetailsService;

        public ExpenseDetailsController(IExpenseDetailsService expenseDetailsService)
        {
            _expenseDetailsService = expenseDetailsService;
        }

        // ✅ Create Expense Details
        [HttpPost("create")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateExpense([FromForm] ExpenseDetailsRequest request)
        {
            try
            {
                var result = await _expenseDetailsService.CreateExpenseDetailsAsync(request);
                return CreatedAtAction(nameof(GetExpenseById), new { expenseDetailsId = result.ExpenseDetailsId }, new
                {
                    message = "Expense created successfully",
                    data = result
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Internal server error", detail = ex.Message });
            }
        }

        // ✅ Get Expense Details by ID
        [HttpGet("{expenseDetailsId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetExpenseById(int expenseDetailsId)
        {
            var result = await _expenseDetailsService.GetExpenseDetailsByIdAsync(expenseDetailsId);
            if (result == null)
                return NotFound(new { message = $"Expense with ID {expenseDetailsId} not found." });

            return Ok(new { message = "Expense fetched successfully", data = result });
        }
        // ✅ Get Expense Details by Employee ID
        [HttpGet("by-employee/{employeeId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetExpensesByEmployeeId(int employeeId)
        {
            var result = await _expenseDetailsService.GetExpenseDetailsByEmployeeIdAsync(employeeId);
            if (result == null || !result.Any())
                return NotFound(new { message = $"No expenses found for employee ID {employeeId}." });

            return Ok(new { message = "Expenses fetched successfully", data = result });
        }


        [HttpPut("update-status")]
        public async Task<IActionResult> UpdateStatus([FromBody] ExpenseStatusUpdateRequest request)
        {
            await _expenseDetailsService.UpdateExpenseDetailsStatusAsync(request.ExpenseDetailsId, request.StatusId);
            return Ok(new { message = "Status updated successfully" });
        }

        // ✅ Get all Expense Details
        [HttpGet("all")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllExpenses()
        {
            var result = await _expenseDetailsService.GetAllExpenseDetailsAsync();
            return Ok(new { message = "Expenses fetched successfully", data = result });
        }
    }
}
