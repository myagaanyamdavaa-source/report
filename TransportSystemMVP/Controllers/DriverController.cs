using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TransportSystemMVP.Data;
using TransportSystemMVP.Models;

namespace TransportSystemMVP.Controllers;

public class DriverController : Controller
{
    private readonly ApplicationDbContext _context;

    public DriverController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string searchString)
    {
        var drivers = _context.Drivers.Include(d => d.Office).AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            drivers = drivers.Where(d => d.FullName.Contains(searchString) || d.DriverLicenseNo.Contains(searchString) || d.Phone.Contains(searchString));
        }

        var model = await drivers.OrderBy(d => d.FullName).ToListAsync();
        ViewBag.SearchString = searchString;

        return View(model);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.OfficeId = new SelectList(await _context.Offices.OrderBy(o => o.Name).ToListAsync(), "Id", "Name");
        return View(new Driver());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Driver driver)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.OfficeId = new SelectList(await _context.Offices.OrderBy(o => o.Name).ToListAsync(), "Id", "Name", driver.OfficeId);
            return View(driver);
        }

        _context.Add(driver);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var driver = await _context.Drivers.FindAsync(id);
        if (driver == null)
        {
            return NotFound();
        }

        ViewBag.OfficeId = new SelectList(await _context.Offices.OrderBy(o => o.Name).ToListAsync(), "Id", "Name", driver.OfficeId);
        return View("Create", driver);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Driver driver)
    {
        if (id != driver.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            ViewBag.OfficeId = new SelectList(await _context.Offices.OrderBy(o => o.Name).ToListAsync(), "Id", "Name", driver.OfficeId);
            return View("Create", driver);
        }

        try
        {
            _context.Update(driver);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Drivers.AnyAsync(d => d.Id == id))
            {
                return NotFound();
            }

            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var driver = await _context.Drivers.FindAsync(id);
        if (driver == null)
        {
            return NotFound();
        }

        _context.Drivers.Remove(driver);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
