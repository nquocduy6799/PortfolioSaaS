using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioSaaS.Data;
using PortfolioSaaS.Models;
using PortfolioSaaS.Services;
using System.Security.Claims;

namespace PortfolioSaaS.Controllers;

[Authorize]
public class ProjectController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ICloudinaryService _cloudinary;

    public ProjectController(ApplicationDbContext context, ICloudinaryService cloudinary)
    {
        _context = context;
        _cloudinary = cloudinary;
    }

    // GET: /Project
    public async Task<IActionResult> Index()
    {
        var adminUserId = GetRequiredAdminUserId();
        var projects = await _context.Projects
            .Where(p => p.AdminUserId == adminUserId)
            .ToListAsync();
        return View(projects);
    }

    // GET: /Project/Details/1
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var adminUserId = GetRequiredAdminUserId();
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == id && p.AdminUserId == adminUserId);
        if (project == null) return NotFound();

        return View(project);
    }

    // GET: /Project/Create
    [Authorize]
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Project/Create
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Project model, IFormFile? ImageFile)
    {
        if (!ModelState.IsValid) return View(model);

        if (ImageFile != null && ImageFile.Length > 0)
        {
            try
            {
                var url = await _cloudinary.UploadImageAsync(ImageFile, "portfolio/projects");
                if (!string.IsNullOrEmpty(url))
                    model.ImagePath = url;
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("ImageFile", $"Lỗi upload ảnh: {ex.Message}");
            }
        }

        if (!ModelState.IsValid) return View(model);

        model.AdminUserId = GetRequiredAdminUserId();
        _context.Projects.Add(model);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Thêm dự án thành công!";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Project/Edit/1
    [Authorize]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var adminUserId = GetRequiredAdminUserId();
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == id && p.AdminUserId == adminUserId);
        if (project == null) return NotFound();

        return View(project);
    }

    // POST: /Project/Edit/1
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Project model, IFormFile? ImageFile)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid) return View(model);

        try
        {
            var adminUserId = GetRequiredAdminUserId();
            var project = await _context.Projects
                .FirstOrDefaultAsync(p => p.Id == id && p.AdminUserId == adminUserId);
            if (project == null) return NotFound();

            project.Title = model.Title;
            project.Description = model.Description;
            project.GitHubLink = model.GitHubLink;

            if (ImageFile != null && ImageFile.Length > 0)
            {
                try
                {
                    var oldPublicId = CloudinaryService.ExtractPublicId(project.ImagePath);
                    if (!string.IsNullOrEmpty(oldPublicId))
                        await _cloudinary.DeleteImageAsync(oldPublicId);

                    var url = await _cloudinary.UploadImageAsync(ImageFile, "portfolio/projects");
                    if (!string.IsNullOrEmpty(url))
                        project.ImagePath = url;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("ImageFile", $"Lỗi upload ảnh: {ex.Message}");
                    return View(model);
                }
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Cập nhật dự án thành công!";
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Projects.AnyAsync(p => p.Id == id && p.AdminUserId == GetRequiredAdminUserId()))
                return NotFound();
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: /Project/Delete/1
    [Authorize]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var adminUserId = GetRequiredAdminUserId();
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == id && p.AdminUserId == adminUserId);
        if (project == null) return NotFound();

        return View(project);
    }

    // POST: /Project/Delete/1
    [Authorize]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var adminUserId = GetRequiredAdminUserId();
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == id && p.AdminUserId == adminUserId);
        if (project != null)
        {
            var publicId = CloudinaryService.ExtractPublicId(project.ImagePath);
            if (!string.IsNullOrEmpty(publicId))
                await _cloudinary.DeleteImageAsync(publicId);

            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Xoá dự án thành công!";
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
