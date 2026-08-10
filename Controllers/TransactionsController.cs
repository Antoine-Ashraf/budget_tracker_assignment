using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using budget_tracker_assignment.DataAccess;
using budget_tracker_assignment.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using budget_tracker_assignment.Helpers;

namespace budget_tracker_assignment.Controllers
{
    public class TransactionsController : Controller
    {
        private readonly BudgetTrackerContext _context;

        // Matches the string date/time format already stored in the database
        // (e.g. "2026-01-15T09:00:00").
        private const string TimestampFormat = "yyyy-MM-ddTHH:mm:ss";

        public TransactionsController(BudgetTrackerContext context)
        {
            _context = context;
        }

        // GET: Transactions
        // GET: Transactions
public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int? pageNumber)
{
    ViewData["CurrentSort"] = sortOrder;
    ViewData["DateSortParm"] = string.IsNullOrEmpty(sortOrder) ? "date_desc" : "";
    ViewData["DescSortParm"] = sortOrder == "desc_asc" ? "desc_desc" : "desc_asc";
    ViewData["DebitSortParm"] = sortOrder == "debit_asc" ? "debit_desc" : "debit_asc";
    ViewData["CreditSortParm"] = sortOrder == "credit_asc" ? "credit_desc" : "credit_asc";
    ViewData["CatSortParm"] = sortOrder == "cat_asc" ? "cat_desc" : "cat_asc";

    if (searchString != null)
    {
        pageNumber = 1;
    }
    else
    {
        searchString = currentFilter;
    }
    ViewData["CurrentFilter"] = searchString;

    var query = _context.Transactions
        .Include(t => t.Category)
        .AsNoTracking()
        .AsQueryable();

    if (!string.IsNullOrEmpty(searchString))
    {
        query = query.Where(t => 
            (t.Description != null && t.Description.Contains(searchString)) || 
            (t.Category != null && t.Category.Name.Contains(searchString)));
    }

    var rows = query.Select(t => new TransactionIndexViewModel
    {
        Id = t.Id,
        Date = t.TransactionDate,
        Description = t.Description,
        CategoryName = t.Category.Name,
        Debit = t.TransactionType == "Expense" ? t.Amount : (double?)null,
        Credit = t.TransactionType == "Income" ? t.Amount : (double?)null
    });

    rows = sortOrder switch
    {
        "date_asc" => rows.OrderBy(r => r.Date),
        "desc_asc" => rows.OrderBy(r => r.Description),
        "desc_desc" => rows.OrderByDescending(r => r.Description),
        "cat_asc" => rows.OrderBy(r => r.CategoryName),
        "cat_desc" => rows.OrderByDescending(r => r.CategoryName),
        "debit_asc" => rows.OrderBy(r => r.Debit == null).ThenBy(r => r.Debit),
        "debit_desc" => rows.OrderBy(r => r.Debit == null).ThenByDescending(r => r.Debit),
        "credit_asc" => rows.OrderBy(r => r.Credit == null).ThenBy(r => r.Credit),
        "credit_desc" => rows.OrderBy(r => r.Credit == null).ThenByDescending(r => r.Credit),
        _ => rows.OrderByDescending(r => r.Date)
    };

    int pageSize = 20;
    return View(await PaginatedList<TransactionIndexViewModel>.CreateAsync(rows, pageNumber ?? 1, pageSize));
}

        // GET: Transactions/Create
        public IActionResult Create()
        {
            PopulateSelectLists();
            return View(new CreateTransactionViewModel());
        }

        // POST: Transactions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTransactionViewModel vm)
        {
            // "Category must be a valid category" - confirm it exists in the DB.
            if (vm.CategoryId != null &&
                !await _context.Categories.AnyAsync(c => c.Id == vm.CategoryId))
            {
                ModelState.AddModelError(nameof(vm.CategoryId), "Please select a valid category.");
            }

            if (!ModelState.IsValid)
            {
                PopulateSelectLists(vm.Type, vm.CategoryId);
                return View(vm);
            }

            string now = DateTime.Now.ToString(TimestampFormat);

            var transaction = new Transaction
            {
                Amount = vm.Amount!.Value,
                TransactionDate = vm.Date!.Value,
                TransactionType = vm.Type!,
                CategoryId = vm.CategoryId!.Value,
                Description = vm.Description,
                CreatedAt = now,   // set by the app, not the form
                UpdatedAt = now
            };

            _context.Add(transaction);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Transactions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // FIX: id is int (matching Transaction.Id). The previous "long"
            // parameter caused FindAsync to throw a key-type-mismatch exception.
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null)
            {
                return NotFound();
            }

            var vm = new EditTransactionViewModel
            {
                Id = transaction.Id,
                Amount = transaction.Amount,
                Date = transaction.TransactionDate,
                Type = transaction.TransactionType,
                CategoryId = transaction.CategoryId,
                Description = transaction.Description
            };

            PopulateSelectLists(vm.Type, vm.CategoryId);
            return View(vm);
        }

        // POST: Transactions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditTransactionViewModel vm)
        {
            if (id != vm.Id)
            {
                return NotFound();
            }

            if (vm.CategoryId != null &&
                !await _context.Categories.AnyAsync(c => c.Id == vm.CategoryId))
            {
                ModelState.AddModelError(nameof(vm.CategoryId), "Please select a valid category.");
            }

            if (!ModelState.IsValid)
            {
                PopulateSelectLists(vm.Type, vm.CategoryId);
                return View(vm);
            }

            // Load the tracked entity so CreatedAt is preserved and the
            // NOT NULL timestamp columns stay populated.
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null)
            {
                return NotFound();
            }

            transaction.Amount = vm.Amount!.Value;
            transaction.TransactionDate = vm.Date!.Value;
            transaction.TransactionType = vm.Type!;
            transaction.CategoryId = vm.CategoryId!.Value;
            transaction.Description = vm.Description;
            transaction.UpdatedAt = DateTime.Now.ToString(TimestampFormat);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TransactionExists(vm.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Transactions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction != null)
            {
                _context.Transactions.Remove(transaction);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool TransactionExists(int id)
        {
            return _context.Transactions.Any(e => e.Id == id);
        }

        /// <summary>
        /// Builds the Category and Type dropdown lists. Always called on every
        /// GET and on every invalid POST, so the dropdowns are never empty
        /// (the previous code left ViewBag.CategoryId unset).
        /// </summary>
        private void PopulateSelectLists(string? selectedType = null, int? selectedCategoryId = null)
        {
            var categories = _context.Categories
                .OrderBy(c => c.Name)
                .ToList();

            ViewBag.CategoryId = new SelectList(categories, "Id", "Name", selectedCategoryId);

            var types = new List<string> { "Income", "Expense" };
            ViewBag.TransactionType = new SelectList(types, selectedType);
        }
    }
}
