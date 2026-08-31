using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TransportSystemMVP.Data;
using TransportSystemMVP.Models;

namespace TransportSystemMVP.Controllers;

[Authorize(Roles = "Admin,Manager")]
public class RevenueController : Controller
{
    private readonly ApplicationDbContext _context;

    public RevenueController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string searchString, string? type)
    {
        var query = _context.RevenueEntries
            .Include(r => r.Contract)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            query = query.Where(r =>
                r.Type.Contains(searchString) ||
                r.Description.Contains(searchString) ||
                (r.Contract != null && r.Contract.ContractNo.Contains(searchString)));
        }

        if (!string.IsNullOrWhiteSpace(type) && type != "All")
        {
            query = query.Where(r => r.Type == type);
        }

        var model = await query.OrderByDescending(r => r.EntryDate).ToListAsync();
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

        return View(new RevenueEntry
        {
            EntryDate = DateTime.Today,
            Type = "Revenue"
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RevenueEntry revenueEntry)
    {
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
                revenueEntry.ContractId);
            return View(revenueEntry);
        }

        _context.RevenueEntries.Add(revenueEntry);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var revenue = await _context.RevenueEntries.FindAsync(id);
        if (revenue == null) return NotFound();

        ViewBag.ContractId = new SelectList(
            await _context.Contracts
                .Include(c => c.Driver)
                .Include(c => c.Vehicle)
                .OrderBy(c => c.ContractNo)
                .ToListAsync(),
            "Id",
            "ContractNo",
            revenue.ContractId);

        return View("Create", revenue);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, RevenueEntry revenueEntry)
    {
        if (id != revenueEntry.Id) return NotFound();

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
                revenueEntry.ContractId);
            return View("Create", revenueEntry);
        }

        try
        {
            _context.Update(revenueEntry);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.RevenueEntries.AnyAsync(r => r.Id == id)) return NotFound();
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var revenue = await _context.RevenueEntries.FindAsync(id);
        if (revenue == null) return NotFound();

        _context.RevenueEntries.Remove(revenue);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
