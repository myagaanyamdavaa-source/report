using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransportSystemMVP.Data;
using TransportSystemMVP.Models;

namespace TransportSystemMVP.Controllers;

public class OfficeController : Controller
{
    private readonly ApplicationDbContext _context;

    public OfficeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string searchString)
    {
        var offices = from o in _context.Offices select o;

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            offices = offices.Where(o => o.Name.Contains(searchString) || o.Code.Contains(searchString) || o.Phone.Contains(searchString));
        }

        var model = await offices.OrderBy(o => o.Name).ToListAsync();
        ViewBag.SearchString = searchString;

        return View(model);
    }

    public IActionResult Create()
    {
        return View(new Office());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Office office)
    {
        if (!ModelState.IsValid)
        {
            return View(office);
        }

        _context.Add(office);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var office = await _context.Offices.FindAsync(id);
        if (office == null)
        {
            return NotFound();
        }

        return View("Create", office);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Office office)
    {
        if (id != office.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View("Create", office);
        }

        try
        {
            _context.Update(office);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Offices.AnyAsync(o => o.Id == id))
            {
                return NotFound();
            }

            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var office = await _context.Offices.FindAsync(id);
        if (office == null)
        {
            return NotFound();
        }

        _context.Offices.Remove(office);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
