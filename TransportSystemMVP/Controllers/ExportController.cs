using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransportSystemMVP.Data;
using TransportSystemMVP.Helpers;

namespace TransportSystemMVP.Controllers;

[Authorize(Roles = "Admin,Manager")]
public class ExportController : Controller
{
    private readonly ApplicationDbContext _context;

    public ExportController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Office()
    {
        var data = await _context.Offices.OrderBy(o => o.Name).ToListAsync();
        return File(ExportHelper.ToCsv(data), "text/csv", "offices.csv");
    }

    public async Task<IActionResult> Driver()
    {
        var data = await _context.Drivers.Include(d => d.Office).OrderBy(d => d.FullName).ToListAsync();
        return File(ExportHelper.ToCsv(data), "text/csv", "drivers.csv");
    }

    public async Task<IActionResult> Vehicle()
    {
        var data = await _context.Vehicles.Include(v => v.Office).OrderBy(v => v.PlateNo).ToListAsync();
        return File(ExportHelper.ToCsv(data), "text/csv", "vehicles.csv");
    }

    public async Task<IActionResult> Contract()
    {
        var data = await _context.Contracts.Include(c => c.Driver).Include(c => c.Vehicle).Include(c => c.Tariff).OrderBy(c => c.ContractNo).ToListAsync();
        return File(ExportHelper.ToCsv(data), "text/csv", "contracts.csv");
    }

    public async Task<IActionResult> Invoice()
    {
        var data = await _context.Invoices.Include(i => i.Contract).OrderByDescending(i => i.IssueDate).ToListAsync();
        return File(ExportHelper.ToCsv(data), "text/csv", "invoices.csv");
    }
}
