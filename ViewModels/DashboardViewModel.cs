using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace budget_tracker_assignment.ViewModels;

public class DashboardViewModel
{
    public string SelectedMonth { get; set; } = null!;
    public List<SelectListItem> AvailableMonths { get; set; } = new();
    
    public double TotalIncome { get; set; }
    public double TotalExpenses { get; set; }
    
    public List<TransactionIndexViewModel> RecentTransactions { get; set; } = new();
    public List<AllocationProgressViewModel> Allocations { get; set; } = new();
}

public class AllocationProgressViewModel
{
    public string CategoryName { get; set; } = null!;
    public double AllocatedAmount { get; set; }
    public double SpentAmount { get; set; }
    public double RemainingAmount => AllocatedAmount - SpentAmount;
}