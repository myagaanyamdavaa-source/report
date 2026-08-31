using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TransportSystemMVP.Data;

namespace TransportSystemMVP.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var dashboard = new
        {
            Offices = _context.Offices.Count(),
            Drivers = _context.Drivers.Count(),
            Vehicles = _context.Vehicles.Count(),
            Contracts = _context.Contracts.Count(),
            Revenue = _context.RevenueEntries.Sum(x => x.Amount),
            Expense = _context.ExpenseEntries.Sum(x => x.Amount)
        };

        return View(dashboard);
    }
}
