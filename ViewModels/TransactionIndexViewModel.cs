using System;
using System.ComponentModel.DataAnnotations;

namespace budget_tracker_assignment.ViewModels;

/// <summary>
/// One row of the Transactions Index table. The entity's single Amount is
/// split into Debit / Credit depending on the transaction type, so the columns
/// shown are Date, Description, Debit, Credit (+ Actions).
/// </summary>
public class TransactionIndexViewModel
{
    public int Id { get; set; }

    [Display(Name = "Date")]
    public DateOnly Date { get; set; }

    [Display(Name = "Description")]
    public string? Description { get; set; }

    // Populated for Expense transactions (otherwise null).
    [Display(Name = "Debit")]
    public double? Debit { get; set; }

    // Populated for Income transactions (otherwise null).
    [Display(Name = "Credit")]
    public double? Credit { get; set; }
}
