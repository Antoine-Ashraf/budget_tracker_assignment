using System;
using System.ComponentModel.DataAnnotations;

namespace budget_tracker_assignment.ViewModels;

/// <summary>
/// Backs the Transactions/Edit form. Same editable fields as Create, plus the
/// Id needed to locate the record being updated.
/// </summary>
public class EditTransactionViewModel
{
    [Required]
    public int Id { get; set; }

    [Required(ErrorMessage = "Amount is required.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0.")]
    [Display(Name = "Amount")]
    public double? Amount { get; set; }

    [Required(ErrorMessage = "Date is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "Date")]
    public DateOnly? Date { get; set; }

    [Required(ErrorMessage = "Type is required.")]
    [RegularExpression("^(Income|Expense)$", ErrorMessage = "Type must be either Income or Expense.")]
    [Display(Name = "Type")]
    public string? Type { get; set; }

    [Required(ErrorMessage = "Category is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid category.")]
    [Display(Name = "Category")]
    public int? CategoryId { get; set; }

    [Display(Name = "Description")]
    public string? Description { get; set; }
}
