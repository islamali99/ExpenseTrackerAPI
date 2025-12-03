using System.ComponentModel.DataAnnotations;
using ExpenseTrackerAPI.Models;

namespace ExpenseTrackerAPI.DTOs;

public class CreateExpenseRequest
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    public decimal Amount { get; set; }

    [Required]
    public ExpenseCategory Category { get; set; }

    [Required]
    public DateTime Date { get; set; }
}

public class UpdateExpenseRequest
{
    [StringLength(200, MinimumLength = 1)]
    public string? Description { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    public decimal? Amount { get; set; }

    public ExpenseCategory? Category { get; set; }

    public DateTime? Date { get; set; }
}

public class ExpenseResponse
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Category { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public enum ExpenseFilter
{
    None,
    PastWeek,
    PastMonth,
    Past3Months,
    Custom
}

public class ExpenseFilterRequest
{
    public ExpenseFilter Filter { get; set; } = ExpenseFilter.None;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
