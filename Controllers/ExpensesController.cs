using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ExpenseTrackerAPI.Data;
using ExpenseTrackerAPI.DTOs;
using ExpenseTrackerAPI.Models;

namespace ExpenseTrackerAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ExpensesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ExpensesController(ApplicationDbContext context)
    {
        _context = context;
    }

    private int GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
        {
            throw new UnauthorizedAccessException("User ID not found in token");
        }
        return userId;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ExpenseResponse>>> GetExpenses([FromQuery] ExpenseFilterRequest? filter)
    {
        var userId = GetUserId();
        var query = _context.Expenses.Where(e => e.UserId == userId);

        // Apply filters
        if (filter != null)
        {
            var now = DateTime.UtcNow;
            
            switch (filter.Filter)
            {
                case ExpenseFilter.PastWeek:
                    var oneWeekAgo = now.AddDays(-7);
                    query = query.Where(e => e.Date >= oneWeekAgo && e.Date <= now);
                    break;
                
                case ExpenseFilter.PastMonth:
                    var oneMonthAgo = now.AddMonths(-1);
                    query = query.Where(e => e.Date >= oneMonthAgo && e.Date <= now);
                    break;
                
                case ExpenseFilter.Past3Months:
                    var threeMonthsAgo = now.AddMonths(-3);
                    query = query.Where(e => e.Date >= threeMonthsAgo && e.Date <= now);
                    break;
                
                case ExpenseFilter.Custom:
                    if (filter.StartDate.HasValue && filter.EndDate.HasValue)
                    {
                        query = query.Where(e => e.Date >= filter.StartDate.Value && e.Date <= filter.EndDate.Value);
                    }
                    else if (filter.StartDate.HasValue)
                    {
                        query = query.Where(e => e.Date >= filter.StartDate.Value);
                    }
                    else if (filter.EndDate.HasValue)
                    {
                        query = query.Where(e => e.Date <= filter.EndDate.Value);
                    }
                    break;
            }
        }

        var expenses = await query
            .OrderByDescending(e => e.Date)
            .Select(e => new ExpenseResponse
            {
                Id = e.Id,
                Description = e.Description,
                Amount = e.Amount,
                Category = e.Category.ToString(),
                Date = e.Date,
                CreatedAt = e.CreatedAt,
                UpdatedAt = e.UpdatedAt
            })
            .ToListAsync();

        return Ok(expenses);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ExpenseResponse>> GetExpense(int id)
    {
        var userId = GetUserId();
        var expense = await _context.Expenses
            .Where(e => e.Id == id && e.UserId == userId)
            .Select(e => new ExpenseResponse
            {
                Id = e.Id,
                Description = e.Description,
                Amount = e.Amount,
                Category = e.Category.ToString(),
                Date = e.Date,
                CreatedAt = e.CreatedAt,
                UpdatedAt = e.UpdatedAt
            })
            .FirstOrDefaultAsync();

        if (expense == null)
        {
            return NotFound(new { message = "Expense not found" });
        }

        return Ok(expense);
    }

    [HttpPost]
    public async Task<ActionResult<ExpenseResponse>> CreateExpense(CreateExpenseRequest request)
    {
        var userId = GetUserId();

        var expense = new Expense
        {
            Description = request.Description,
            Amount = request.Amount,
            Category = request.Category,
            Date = request.Date,
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Expenses.Add(expense);
        await _context.SaveChangesAsync();

        var response = new ExpenseResponse
        {
            Id = expense.Id,
            Description = expense.Description,
            Amount = expense.Amount,
            Category = expense.Category.ToString(),
            Date = expense.Date,
            CreatedAt = expense.CreatedAt,
            UpdatedAt = expense.UpdatedAt
        };

        return CreatedAtAction(nameof(GetExpense), new { id = expense.Id }, response);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ExpenseResponse>> UpdateExpense(int id, UpdateExpenseRequest request)
    {
        var userId = GetUserId();
        var expense = await _context.Expenses
            .FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);

        if (expense == null)
        {
            return NotFound(new { message = "Expense not found" });
        }

        // Update only provided fields
        if (request.Description != null)
        {
            expense.Description = request.Description;
        }

        if (request.Amount.HasValue)
        {
            expense.Amount = request.Amount.Value;
        }

        if (request.Category.HasValue)
        {
            expense.Category = request.Category.Value;
        }

        if (request.Date.HasValue)
        {
            expense.Date = request.Date.Value;
        }

        expense.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        var response = new ExpenseResponse
        {
            Id = expense.Id,
            Description = expense.Description,
            Amount = expense.Amount,
            Category = expense.Category.ToString(),
            Date = expense.Date,
            CreatedAt = expense.CreatedAt,
            UpdatedAt = expense.UpdatedAt
        };

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteExpense(int id)
    {
        var userId = GetUserId();
        var expense = await _context.Expenses
            .FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);

        if (expense == null)
        {
            return NotFound(new { message = "Expense not found" });
        }

        _context.Expenses.Remove(expense);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
