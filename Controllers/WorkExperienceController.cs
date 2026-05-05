using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioSaaS.Data;
using PortfolioSaaS.Models;
using System.Security.Claims;

namespace PortfolioSaaS.Controllers;

[Authorize]
public class WorkExperienceController : Controller
{
    private readonly ApplicationDbContext _context;

    public WorkExperienceController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /WorkExperience
    public async Task<IActionResult> Index()
    {
        var items = await _context.WorkExperiences
            .Where(w => w.AdminUserId == GetRequiredAdminUserId())
            .OrderBy(w => w.SortOrder)
            .ThenByDescending(w => w.Year)
            .ToListAsync();
        return View(items);
    }

    // GET: /WorkExperience/Create
    [Authorize]
    public IActionResult Create()
    {
        return View();
    }

    // POST: /WorkExperience/Create
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(WorkExperience model)
    {
        if (!ModelState.IsValid) return View(model);

        model.AdminUserId = GetRequiredAdminUserId();
        _context.WorkExperiences.Add(model);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Thêm kinh nghiệm thành công!";
        return RedirectToAction(nameof(Index));
    }

    // GET: /WorkExperience/Edit/1
    [Authorize]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var adminUserId = GetRequiredAdminUserId();
        var item = await _context.WorkExperiences
            .FirstOrDefaultAsync(w => w.Id == id && w.AdminUserId == adminUserId);
        if (item == null) return NotFound();

        return View(item);
    }

    // POST: /WorkExperience/Edit/1
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, WorkExperience model)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid) return View(model);

        try
        {
            var adminUserId = GetRequiredAdminUserId();
            var item = await _context.WorkExperiences
                .FirstOrDefaultAsync(w => w.Id == id && w.AdminUserId == adminUserId);
            if (item == null) return NotFound();

            item.Year = model.Year;
            item.Role = model.Role;
            item.Company = model.Company;
            item.Description = model.Description;
            item.SortOrder = model.SortOrder;

            await _context.SaveChangesAsync();
            TempData["Success"] = "Cập nhật kinh nghiệm thành công!";
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.WorkExperiences.AnyAsync(w => w.Id == id && w.AdminUserId == GetRequiredAdminUserId()))
                return NotFound();
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: /WorkExperience/Delete/1
    [Authorize]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var adminUserId = GetRequiredAdminUserId();
        var item = await _context.WorkExperiences
            .FirstOrDefaultAsync(w => w.Id == id && w.AdminUserId == adminUserId);
        if (item == null) return NotFound();

        return View(item);
    }

    // POST: /WorkExperience/Delete/1
    [Authorize]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var adminUserId = GetRequiredAdminUserId();
        var item = await _context.WorkExperiences
            .FirstOrDefaultAsync(w => w.Id == id && w.AdminUserId == adminUserId);
        if (item != null)
        {
            _context.WorkExperiences.Remove(item);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Xoá kinh nghiệm thành công!";
        }

        return RedirectToAction(nameof(Index));
    }

    private int GetRequiredAdminUserId()
    {
        var idValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (int.TryParse(idValue, out var id))
            return id;

        throw new InvalidOperationException("Admin user id is missing from the login session.");
    }
}
