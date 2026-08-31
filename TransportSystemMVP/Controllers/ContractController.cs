using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TransportSystemMVP.Data;
using TransportSystemMVP.Models;

namespace TransportSystemMVP.Controllers;

public class ContractController : Controller
{
    private readonly ApplicationDbContext _context;

    public ContractController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string searchString)
    {
        var contracts = _context.Contracts
            .Include(c => c.Driver)
            .Include(c => c.Vehicle)
            .Include(c => c.Tariff)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            contracts = contracts.Where(c => c.ContractNo.Contains(searchString) || c.Status.Contains(searchString));
        }

        var model = await contracts.OrderBy(c => c.StartDate).ToListAsync();
        ViewBag.SearchString = searchString;

        return View(model);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.DriverId = new SelectList(await _context.Drivers.OrderBy(d => d.FullName).ToListAsync(), "Id", "FullName");
        ViewBag.VehicleId = new SelectList(await _context.Vehicles.OrderBy(v => v.PlateNo).ToListAsync(), "Id", "PlateNo");
        ViewBag.TariffId = new SelectList(await _context.Tariffs.OrderBy(t => t.Name).ToListAsync(), "Id", "Name");

        return View(new Contract());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Contract contract)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.DriverId = new SelectList(await _context.Drivers.OrderBy(d => d.FullName).ToListAsync(), "Id", "FullName", contract.DriverId);
            ViewBag.VehicleId = new SelectList(await _context.Vehicles.OrderBy(v => v.PlateNo).ToListAsync(), "Id", "PlateNo", contract.VehicleId);
            ViewBag.TariffId = new SelectList(await _context.Tariffs.OrderBy(t => t.Name).ToListAsync(), "Id", "Name", contract.TariffId);
            return View(contract);
        }

        _context.Add(contract);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var contract = await _context.Contracts.FindAsync(id);
        if (contract == null)
        {
            return NotFound();
        }

        ViewBag.DriverId = new SelectList(await _context.Drivers.OrderBy(d => d.FullName).ToListAsync(), "Id", "FullName", contract.DriverId);
        ViewBag.VehicleId = new SelectList(await _context.Vehicles.OrderBy(v => v.PlateNo).ToListAsync(), "Id", "PlateNo", contract.VehicleId);
        ViewBag.TariffId = new SelectList(await _context.Tariffs.OrderBy(t => t.Name).ToListAsync(), "Id", "Name", contract.TariffId);

        return View("Create", contract);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Contract contract)
    {
        if (id != contract.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            ViewBag.DriverId = new SelectList(await _context.Drivers.OrderBy(d => d.FullName).ToListAsync(), "Id", "FullName", contract.DriverId);
            ViewBag.VehicleId = new SelectList(await _context.Vehicles.OrderBy(v => v.PlateNo).ToListAsync(), "Id", "PlateNo", contract.VehicleId);
            ViewBag.TariffId = new SelectList(await _context.Tariffs.OrderBy(t => t.Name).ToListAsync(), "Id", "Name", contract.TariffId);
            return View("Create", contract);
        }

        try
        {
            _context.Update(contract);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Contracts.AnyAsync(c => c.Id == id))
            {
                return NotFound();
            }

            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var contract = await _context.Contracts.FindAsync(id);
        if (contract == null)
        {
            return NotFound();
        }

        _context.Contracts.Remove(contract);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
