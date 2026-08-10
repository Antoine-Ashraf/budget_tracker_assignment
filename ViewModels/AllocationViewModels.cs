using System;
using System.ComponentModel.DataAnnotations;

namespace budget_tracker_assignment.ViewModels;

public class CreateAllocationViewModel
{
    [Required(ErrorMessage = "Category is required.")]
    [Display(Name = "Category")]
    public int? CategoryId { get; set; }

    [Required(ErrorMessage = "Amount is required.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0.")]
    public double? Amount { get; set; }
}

public class EditAllocationViewModel : CreateAllocationViewModel
{
    public int Id { get; set; }
}