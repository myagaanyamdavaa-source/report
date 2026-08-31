using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TransportSystemMVP.Data;
using TransportSystemMVP.Models;

namespace TransportSystemMVP.Controllers;

public class VehicleController : Controller
{
    private readonly ApplicationDbContext _context;

    public VehicleController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string searchString)
    {
        var vehicles = _context.Vehicles.Include(v => v.Office).AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            vehicles = vehicles.Where(v => v.PlateNo.Contains(searchString) || v.Type.Contains(searchString) || v.Model.Contains(searchString));
        }

        var model = await vehicles.OrderBy(v => v.PlateNo).ToListAsync();
        ViewBag.SearchString = searchString;

        return View(model);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.OfficeId = new SelectList(await _context.Offices.OrderBy(o => o.Name).ToListAsync(), "Id", "Name");
        return View(new Vehicle());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Vehicle vehicle)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.OfficeId = new SelectList(await _context.Offices.OrderBy(o => o.Name).ToListAsync(), "Id", "Name", vehicle.OfficeId);
            return View(vehicle);
        }

        _context.Add(vehicle);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var vehicle = await _context.Vehicles.FindAsync(id);
        if (vehicle == null)
        {
            return NotFound();
        }

        ViewBag.OfficeId = new SelectList(await _context.Offices.OrderBy(o => o.Name).ToListAsync(), "Id", "Name", vehicle.OfficeId);
        return View("Create", vehicle);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Vehicle vehicle)
    {
        if (id != vehicle.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            ViewBag.OfficeId = new SelectList(await _context.Offices.OrderBy(o => o.Name).ToListAsync(), "Id", "Name", vehicle.OfficeId);
            return View("Create", vehicle);
        }

        try
        {
            _context.Update(vehicle);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Vehicles.AnyAsync(v => v.Id == id))
            {
                return NotFound();
            }

            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var vehicle = await _context.Vehicles.FindAsync(id);
        if (vehicle == null)
        {
            return NotFound();
        }

        _context.Vehicles.Remove(vehicle);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
