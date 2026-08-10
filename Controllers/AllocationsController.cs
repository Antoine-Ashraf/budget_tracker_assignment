using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using budget_tracker_assignment.DataAccess;
using budget_tracker_assignment.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace budget_tracker_assignment.Controllers;

public class AllocationsController : Controller
{
    private readonly BudgetTrackerContext _context;
    private const string TimestampFormat = "yyyy-MM-ddTHH:mm:ss";

    public AllocationsController(BudgetTrackerContext context)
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

        ViewBag.AvailableMonths = availableMonths;
        ViewBag.TargetMonth = targetDate;
        ViewBag.CurrentMonth = currentDate;

        var allocations = await _context.Allocations
            .Include(a => a.Category)
            .Where(a => a.AllocationMonth == targetDate)
            .OrderBy(a => a.Category.Name)
            .ToListAsync();

        return View(allocations);
    }

    public IActionResult Create()
    {
        PopulateCategoryList();
        return View(new CreateAllocationViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateAllocationViewModel vm)
    {
        var currentMonth = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, 1);
        
        if (vm.CategoryId != null && await _context.Allocations.AnyAsync(a => a.CategoryId == vm.CategoryId && a.AllocationMonth == currentMonth))
        {
            ModelState.AddModelError(nameof(vm.CategoryId), "An allocation for this category already exists for the current month.");
        }

        if (!ModelState.IsValid)
        {
            PopulateCategoryList(vm.CategoryId);
            return View(vm);
        }

        string now = DateTime.Now.ToString(TimestampFormat);
        var allocation = new Allocation
        {
            AllocationAmount = vm.Amount!.Value,
            AllocationMonth = currentMonth,
            CategoryId = vm.CategoryId!.Value,
            CreatedAt = now,
            UpdatedAt = now
        };

        _context.Add(allocation);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var allocation = await _context.Allocations.FindAsync(id);
        if (allocation == null) return NotFound();

        var currentMonth = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, 1);
        if (allocation.AllocationMonth != currentMonth)
        {
            return RedirectToAction(nameof(Index)); 
        }

        var vm = new EditAllocationViewModel
        {
            Id = allocation.Id,
            Amount = allocation.AllocationAmount,
            CategoryId = allocation.CategoryId
        };

        PopulateCategoryList(vm.CategoryId);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditAllocationViewModel vm)
    {
        if (id != vm.Id) return NotFound();

        var allocation = await _context.Allocations.FindAsync(id);
        if (allocation == null) return NotFound();

        var currentMonth = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, 1);
        if (allocation.AllocationMonth != currentMonth)
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            PopulateCategoryList(vm.CategoryId);
            return View(vm);
        }

        allocation.AllocationAmount = vm.Amount!.Value;
        allocation.UpdatedAt = DateTime.Now.ToString(TimestampFormat);

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var allocation = await _context.Allocations.FindAsync(id);
        var currentMonth = new DateOnly(DateTime.Now.Year, DateTime.Now.Month, 1);

        if (allocation != null && allocation.AllocationMonth == currentMonth)
        {
            _context.Allocations.Remove(allocation);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private void PopulateCategoryList(int? selectedCategoryId = null)
    {
        var categories = _context.Categories.OrderBy(c => c.Name).ToList();
        ViewBag.CategoryId = new SelectList(categories, "Id", "Name", selectedCategoryId);
    }
}