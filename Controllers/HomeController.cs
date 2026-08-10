using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using budget_tracker_assignment.Models;
using budget_tracker_assignment.DataAccess;
using budget_tracker_assignment.ViewModels;
using System.Collections.Generic;

namespace budget_tracker_assignment.Controllers;

public class HomeController : Controller
{
    private readonly BudgetTrackerContext _context;

    public HomeController(BudgetTrackerContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string month)
    {
        var targetDate = string.IsNullOrEmpty(month) 
            ? new DateOnly(DateTime.Now.Year, DateTime.Now.Month, 1) 
            : DateOnly.Parse(month + "-01");

        var currentDate = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, 1);
        var availableMonths = new List<SelectListItem>();
        for (int i = 0; i <= 6; i++)
        {
            var m = currentDate.AddMonths(-i);
            availableMonths.Add(new SelectListItem 
            { 
                Value = m.ToString("yyyy-MM"), 
                Text = m.ToString("MMMM yyyy"), 
                Selected = m == targetDate 
            });
        }

        var startOfMonth = targetDate;
        var endOfMonth = targetDate.AddMonths(1).AddDays(-1);

        var monthTransactions = await _context.Transactions
            .Include(t => t.Category)
            .Where(t => t.TransactionDate >= startOfMonth && t.TransactionDate <= endOfMonth)
            .ToListAsync();

        var recentTransactions = monthTransactions
            .OrderByDescending(t => t.TransactionDate)
            .ThenByDescending(t => t.Id)
            .Take(5)
            .Select(t => new TransactionIndexViewModel
            {
                Id = t.Id,
                Date = t.TransactionDate,
                Description = t.Description,
                CategoryName = t.Category.Name,
                Debit = t.TransactionType == "Expense" ? t.Amount : null,
                Credit = t.TransactionType == "Income" ? t.Amount : null
            }).ToList();

        var monthAllocations = await _context.Allocations
            .Include(a => a.Category)
            .Where(a => a.AllocationMonth == targetDate)
            .ToListAsync();

        var allocationProgress = monthAllocations.Select(a => new AllocationProgressViewModel
        {
            CategoryName = a.Category.Name,
            AllocatedAmount = a.AllocationAmount,
            SpentAmount = monthTransactions.Where(t => t.CategoryId == a.CategoryId && t.TransactionType == "Expense").Sum(t => t.Amount)
        }).ToList();

        var vm = new DashboardViewModel
        {
            SelectedMonth = targetDate.ToString("yyyy-MM"),
            AvailableMonths = availableMonths,
            TotalIncome = monthTransactions.Where(t => t.TransactionType == "Income").Sum(t => t.Amount),
            TotalExpenses = monthTransactions.Where(t => t.TransactionType == "Expense").Sum(t => t.Amount),
            RecentTransactions = recentTransactions,
            Allocations = allocationProgress
        };

        return View(vm);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}