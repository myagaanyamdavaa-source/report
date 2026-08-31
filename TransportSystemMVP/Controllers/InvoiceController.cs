using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TransportSystemMVP.Data;
using TransportSystemMVP.Models;

namespace TransportSystemMVP.Controllers;

public class InvoiceController : Controller
{
    private readonly ApplicationDbContext _context;

    public InvoiceController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string searchString, string? paymentStatus)
    {
        var invoices = _context.Invoices
            .Include(i => i.Contract)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            invoices = invoices.Where(i => i.InvoiceNo.Contains(searchString) || i.Notes.Contains(searchString));
        }

        if (!string.IsNullOrWhiteSpace(paymentStatus) && paymentStatus != "All")
        {
            invoices = invoices.Where(i => i.PaymentStatus == paymentStatus);
        }

        var model = await invoices.OrderByDescending(i => i.IssueDate).ToListAsync();
        ViewBag.SearchString = searchString;
        ViewBag.PaymentStatus = paymentStatus ?? "All";

        return View(model);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.ContractId = new SelectList(await _context.Contracts
            .Include(c => c.Driver)
            .Include(c => c.Vehicle)
            .OrderBy(c => c.ContractNo)
            .ToListAsync(), "Id", "ContractNo");

        return View(new Invoice());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Invoice invoice)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.ContractId = new SelectList(await _context.Contracts
                .Include(c => c.Driver)
                .Include(c => c.Vehicle)
                .OrderBy(c => c.ContractNo)
                .ToListAsync(), "Id", "ContractNo", invoice.ContractId);
            return View(invoice);
        }

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var invoice = await _context.Invoices.FindAsync(id);
        if (invoice == null) return NotFound();

        ViewBag.ContractId = new SelectList(await _context.Contracts
            .Include(c => c.Driver)
            .Include(c => c.Vehicle)
            .OrderBy(c => c.ContractNo)
            .ToListAsync(), "Id", "ContractNo", invoice.ContractId);

        return View("Create", invoice);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Invoice invoice)
    {
        if (id != invoice.Id) return NotFound();

        if (!ModelState.IsValid)
        {
            ViewBag.ContractId = new SelectList(await _context.Contracts
                .Include(c => c.Driver)
                .Include(c => c.Vehicle)
                .OrderBy(c => c.ContractNo)
                .ToListAsync(), "Id", "ContractNo", invoice.ContractId);
            return View("Create", invoice);
        }

        try
        {
            _context.Update(invoice);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Invoices.AnyAsync(i => i.Id == id)) return NotFound();
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var invoice = await _context.Invoices.FindAsync(id);
        if (invoice == null) return NotFound();

        _context.Invoices.Remove(invoice);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
