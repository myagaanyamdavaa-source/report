using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TransportSystemMVP.Data;
using TransportSystemMVP.Models;

namespace TransportSystemMVP.Controllers;

[Authorize(Roles = "Admin,Manager")]
public class RouteController : Controller
{
    private readonly ApplicationDbContext _context;

    public RouteController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var routes = await _context.Routes
            .Include(r => r.Region)
            .OrderBy(r => r.Region.Name)
            .ThenBy(r => r.Name)
            .ToListAsync();

        return View(routes);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.RegionId = new SelectList(await _context.Regions.OrderBy(r => r.Name).ToListAsync(), "Id", "Name");
        return View(new Route());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Route route)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.RegionId = new SelectList(await _context.Regions.OrderBy(r => r.Name).ToListAsync(), "Id", "Name", route.RegionId);
            return View(route);
        }

        _context.Routes.Add(route);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var route = await _context.Routes.FindAsync(id);
        if (route == null) return NotFound();

        ViewBag.RegionId = new SelectList(await _context.Regions.OrderBy(r => r.Name).ToListAsync(), "Id", "Name", route.RegionId);
        return View("Create", route);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Route route)
    {
        if (id != route.Id) return NotFound();

        if (!ModelState.IsValid)
        {
            ViewBag.RegionId = new SelectList(await _context.Regions.OrderBy(r => r.Name).ToListAsync(), "Id", "Name", route.RegionId);
            return View("Create", route);
        }

        try
        {
            _context.Update(route);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Routes.AnyAsync(r => r.Id == id)) return NotFound();
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var route = await _context.Routes.FindAsync(id);
        if (route == null) return NotFound();

        _context.Routes.Remove(route);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
