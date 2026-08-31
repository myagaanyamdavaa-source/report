using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransportSystemMVP.Data;
using TransportSystemMVP.Helpers;
using TransportSystemMVP.Models;

namespace TransportSystemMVP.Controllers;

[Authorize(Roles = "Admin")]
public class UserManagementController : Controller
{
    private readonly ApplicationDbContext _context;

    public UserManagementController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _context.Users.OrderBy(u => u.UserName).ToListAsync();
        return View(users);
    }

    public IActionResult Create()
    {
        return View(new ApplicationUser());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ApplicationUser user, string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            ModelState.AddModelError(string.Empty, "Нууц үг шаардлагатай.");
            return View(user);
        }

        if (await _context.Users.AnyAsync(u => u.UserName == user.UserName))
        {
            ModelState.AddModelError(string.Empty, "Ижил хэрэглэгчийн нэр байна.");
            return View(user);
        }

        user.PasswordHash = PasswordHelper.HashPassword(password);
        user.IsActive = true;

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound();

        return View("Create", user);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ApplicationUser user, string? password)
    {
        if (id != user.Id) return NotFound();

        var existing = await _context.Users.FindAsync(id);
        if (existing == null) return NotFound();

        existing.UserName = user.UserName;
        existing.FullName = user.FullName;
        existing.Role = user.Role;
        existing.IsActive = user.IsActive;

        if (!string.IsNullOrWhiteSpace(password))
        {
            existing.PasswordHash = PasswordHelper.HashPassword(password);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound();

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
