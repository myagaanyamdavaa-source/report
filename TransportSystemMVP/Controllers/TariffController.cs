using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransportSystemMVP.Data;
using TransportSystemMVP.Models;

namespace TransportSystemMVP.Controllers;

public class TariffController : Controller
{
    private readonly ApplicationDbContext _context;

    public TariffController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var tariffs = await _context.Tariffs
            .OrderBy(t => t.Name)
            .ToListAsync();

        return View(tariffs);
    }

    public IActionResult Create()
    {
        return View(new Tariff());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Tariff tariff)
    {
        if (!ModelState.IsValid)
        {
            return View(tariff);
        }

        _context.Add(tariff);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var tariff = await _context.Tariffs.FindAsync(id);
        if (tariff == null)
        {
            return NotFound();
        }

        return View("Create", tariff);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Tariff tariff)
    {
        if (id != tariff.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View("Create", tariff);
        }

        try
        {
            _context.Update(tariff);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Tariffs.AnyAsync(t => t.Id == id))
            {
                return NotFound();
            }

            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var tariff = await _context.Tariffs.FindAsync(id);
        if (tariff == null)
        {
            return NotFound();
        }

        _context.Tariffs.Remove(tariff);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
