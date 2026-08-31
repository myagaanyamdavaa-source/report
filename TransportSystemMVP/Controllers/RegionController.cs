using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransportSystemMVP.Data;
using TransportSystemMVP.Models;

namespace TransportSystemMVP.Controllers;

[Authorize(Roles = "Admin,Manager")]
public class RegionController : Controller
{
    private readonly ApplicationDbContext _context;

    public RegionController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var regions = await _context.Regions.OrderBy(r => r.Name).ToListAsync();
        return View(regions);
    }

    public IActionResult Create() => View(new Region());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Region region)
    {
        if (!ModelState.IsValid)
        {
            return View(region);
        }

        _context.Regions.Add(region);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var region = await _context.Regions.FindAsync(id);
        if (region == null) return NotFound();

        return View("Create", region);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Region region)
    {
        if (id != region.Id) return NotFound();

        if (!ModelState.IsValid)
        {
            return View("Create", region);
        }

        try
        {
            _context.Update(region);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Regions.AnyAsync(r => r.Id == id)) return NotFound();
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var region = await _context.Regions.FindAsync(id);
        if (region == null) return NotFound();

        _context.Regions.Remove(region);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
