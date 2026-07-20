using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using budget_tracker_assignment.DataAccess;
using System.Linq;
using System.Threading.Tasks;

namespace budget_tracker_assignment.Controllers
{
    public class TransactionsController : Controller
    {
        private readonly BudgetTrackerContext _context;

        public TransactionsController(BudgetTrackerContext context)
        {
            _context = context;
        }

        // GET: Transactions
        public async Task<IActionResult> Index(string sortOrder)
        {
            ViewData["DateSortParm"] = string.IsNullOrEmpty(sortOrder) ? "date_desc" : "";
            ViewData["DescSortParm"] = sortOrder == "desc_asc" ? "desc_desc" : "desc_asc";
            ViewData["AmountSortParm"] = sortOrder == "amt_asc" ? "amt_desc" : "amt_asc";

            var transactions = from t in _context.Transactions select t;

            switch (sortOrder)
            {
                case "date_desc":
                    transactions = transactions.OrderByDescending(t => t.TransactionDate);
                    break;
                case "desc_asc":
                    transactions = transactions.OrderBy(t => t.Description);
                    break;
                case "desc_desc":
                    transactions = transactions.OrderByDescending(t => t.Description);
                    break;
                case "amt_asc":
                    transactions = transactions.OrderBy(t => t.Amount);
                    break;
                case "amt_desc":
                    transactions = transactions.OrderByDescending(t => t.Amount);
                    break;
                default:
                    transactions = transactions.OrderBy(t => t.TransactionDate);
                    break;
            }

            return View(await transactions.AsNoTracking().ToListAsync());
        }

        // GET: Transactions/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Transactions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Amount,TransactionDate,TransactionType,CreatedAt,UpdatedAt,CategoryId,Description")] Transaction transaction)
        {
            if (ModelState.IsValid)
            {
                _context.Add(transaction);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(transaction);
        }

        // GET: Transactions/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null)
            {
                return NotFound();
            }
            return View(transaction);
        }

        // POST: Transactions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("Id,Amount,TransactionDate,TransactionType,CreatedAt,UpdatedAt,CategoryId,Description")] Transaction transaction)
        {
            if (id != transaction.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(transaction);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TransactionExists(transaction.Id))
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
            return View(transaction);
        }


        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction != null)
            {
                _context.Transactions.Remove(transaction);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TransactionExists(long id)
        {
            return _context.Transactions.Any(e => e.Id == id);
        }
    }
}