using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransportSystemMVP.Data;

namespace TransportSystemMVP.Controllers;

[Authorize(Roles = "Admin,Manager")]
public class ReportController : Controller
{
    private readonly ApplicationDbContext _context;

    public ReportController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, string? status)
    {
        var revenueQuery = _context.RevenueEntries.AsQueryable();
        var expenseQuery = _context.ExpenseEntries.AsQueryable();

        if (startDate.HasValue)
        {
            revenueQuery = revenueQuery.Where(r => r.EntryDate >= startDate.Value);
            expenseQuery = expenseQuery.Where(e => e.EntryDate >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            var safeEnd = endDate.Value.Date.AddDays(1);
            revenueQuery = revenueQuery.Where(r => r.EntryDate < safeEnd);
            expenseQuery = expenseQuery.Where(e => e.EntryDate < safeEnd);
        }

        if (!string.IsNullOrWhiteSpace(status) && status != "All")
        {
            revenueQuery = revenueQuery.Where(r => r.Type == status || r.Description.Contains(status));
            expenseQuery = expenseQuery.Where(e => e.Type == status || e.Description.Contains(status));
        }

        var totalRevenue = await revenueQuery.SumAsync(r => (decimal?)r.Amount) ?? 0m;
        var totalExpense = await expenseQuery.SumAsync(e => (decimal?)e.Amount) ?? 0m;
        var totalDrivers = await _context.Drivers.CountAsync();
        var totalVehicles = await _context.Vehicles.CountAsync();
        var openContracts = await _context.Contracts.CountAsync(c => c.Status == "Active");

        ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
        ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");
        ViewBag.Status = status ?? "All";

        var model = new
        {
            TotalRevenue = totalRevenue,
            TotalExpense = totalExpense,
            Net = totalRevenue - totalExpense,
            Drivers = totalDrivers,
            Vehicles = totalVehicles,
            OpenContracts = openContracts
        };

        return View(model);
    }
}
