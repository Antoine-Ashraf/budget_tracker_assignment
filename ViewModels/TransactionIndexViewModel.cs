using System;
using System.ComponentModel.DataAnnotations;

namespace budget_tracker_assignment.ViewModels;

public class TransactionIndexViewModel
{
    public int Id { get; set; }

    [Display(Name = "Date")]
    public DateOnly Date { get; set; }

    [Display(Name = "Category")]
    public string? CategoryName { get; set; }

    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Display(Name = "Debit")]
    public double? Debit { get; set; }

    [Display(Name = "Credit")]
    public double? Credit { get; set; }
}