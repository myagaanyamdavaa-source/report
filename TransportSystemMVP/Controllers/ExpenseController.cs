using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TransportSystemMVP.Data;
using TransportSystemMVP.Models;

namespace TransportSystemMVP.Controllers;

[Authorize(Roles = "Admin,Manager")]
public class ExpenseController : Controller
{
    private readonly ApplicationDbContext _context;

    public ExpenseController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string searchString, string? type)
    {
        var query = _context.ExpenseEntries
            .Include(e => e.Contract)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            query = query.Where(e =>
                e.Type.Contains(searchString) ||
                e.Description.Contains(searchString) ||
                (e.Contract != null && e.Contract.ContractNo.Contains(searchString)));
        }

        if (!string.IsNullOrWhiteSpace(type) && type != "All")
        {
            query = query.Where(e => e.Type == type);
        }

        var model = await query.OrderByDescending(e => e.EntryDate).ToListAsync();
        ViewBag.SearchString = searchString;
        ViewBag.Type = type ?? "All";

        return View(model);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.ContractId = new SelectList(
            await _context.Contracts
                .Include(c => c.Driver)
                .Include(c => c.Vehicle)
                .OrderBy(c => c.ContractNo)
                .ToListAsync(),
            "Id",
            "ContractNo");

        return View(new ExpenseEntry
        {
            EntryDate = DateTime.Today,
            Type = "Expense"
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ExpenseEntry expenseEntry, string? bulkRows)
    {
        if (!string.IsNullOrWhiteSpace(bulkRows))
        {
            var rows = ParseBulkRows(bulkRows);
            if (rows.Count == 0)
            {
                ModelState.AddModelError(string.Empty, "Copy-paste хийсэн мөрүүдийг таньж чадсангүй. Формат: ContractNo | Type | Amount | EntryDate | Description");
            }
            else
            {
                foreach (var item in rows)
                {
                    var contractId = item.ContractId;
                    _context.ExpenseEntries.Add(new ExpenseEntry
                    {
                        Type = item.Type,
                        Amount = item.Amount,
                        EntryDate = item.EntryDate,
                        Description = item.Description,
                        ContractId = contractId
                    });
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
        }

        if (!ModelState.IsValid)
        {
            ViewBag.ContractId = new SelectList(
                await _context.Contracts
                    .Include(c => c.Driver)
                    .Include(c => c.Vehicle)
                    .OrderBy(c => c.ContractNo)
                    .ToListAsync(),
                "Id",
                "ContractNo",
                expenseEntry.ContractId);
            return View(expenseEntry);
        }

        _context.ExpenseEntries.Add(expenseEntry);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var expense = await _context.ExpenseEntries.FindAsync(id);
        if (expense == null) return NotFound();

        ViewBag.ContractId = new SelectList(
            await _context.Contracts
                .Include(c => c.Driver)
                .Include(c => c.Vehicle)
                .OrderBy(c => c.ContractNo)
                .ToListAsync(),
            "Id",
            "ContractNo",
            expense.ContractId);

        return View("Create", expense);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ExpenseEntry expenseEntry)
    {
        if (id != expenseEntry.Id) return NotFound();

        if (!ModelState.IsValid)
        {
            ViewBag.ContractId = new SelectList(
                await _context.Contracts
                    .Include(c => c.Driver)
                    .Include(c => c.Vehicle)
                    .OrderBy(c => c.ContractNo)
                    .ToListAsync(),
                "Id",
                "ContractNo",
                expenseEntry.ContractId);
            return View("Create", expenseEntry);
        }

        try
        {
            _context.Update(expenseEntry);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.ExpenseEntries.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var expense = await _context.ExpenseEntries.FindAsync(id);
        if (expense == null) return NotFound();

        _context.ExpenseEntries.Remove(expense);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private List<(int? ContractId, string Type, decimal Amount, DateTime EntryDate, string Description)> ParseBulkRows(string bulkRows)
    {
        var results = new List<(int? ContractId, string Type, decimal Amount, DateTime EntryDate, string Description)>();

        var lines = bulkRows.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
        foreach (var line in lines)
        {
            var row = line.Trim();
            if (string.IsNullOrWhiteSpace(row)) continue;

            var cells = row
                .Split(new[] { "\t", ";", "," }, StringSplitOptions.None)
                .Select(c => c.Trim())
                .ToArray();

            if (cells.Length < 5) continue;

            var contractRef = cells[0];
            var type = cells[1];
            if (!decimal.TryParse(cells[2], out var amount)) continue;
            if (!DateTime.TryParse(cells[3], out var entryDate)) continue;

            var description = cells.Length > 4 ? string.Join(" | ", cells.Skip(4)) : string.Empty;

            var contractId = _context.Contracts
                .Where(c => c.ContractNo == contractRef)
                .Select(c => (int?)c.Id)
                .FirstOrDefault();

            results.Add((contractId, type, amount, entryDate, description));
        }

        return results;
    }
}
