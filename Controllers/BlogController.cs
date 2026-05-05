using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioSaaS.Data;
using PortfolioSaaS.Models;
using PortfolioSaaS.Services;
using System.Security.Claims;

namespace PortfolioSaaS.Controllers;

public class BlogController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ICloudinaryService _cloudinary;

    public BlogController(ApplicationDbContext context, ICloudinaryService cloudinary)
    {
        _context = context;
        _cloudinary = cloudinary;
    }

    // GET: /Blog
    public async Task<IActionResult> Index()
    {
        var posts = await _context.BlogPosts
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
        return View(posts);
    }

    // GET: /Blog/Details/1
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var post = await _context.BlogPosts
            .FirstOrDefaultAsync(b => b.Id == id);
        if (post == null) return NotFound();

        return View(post);
    }

    // GET: /Blog/Create
    [Authorize]
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Blog/Create
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BlogPost model, IFormFile? ImageFile)
    {
        if (!ModelState.IsValid) return View(model);

        if (ImageFile != null && ImageFile.Length > 0)
        {
            try
            {
                var url = await _cloudinary.UploadImageAsync(ImageFile, "portfolio/blog");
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
        model.CreatedAt = DateTime.UtcNow;
        _context.BlogPosts.Add(model);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Thêm bài viết thành công!";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Blog/Edit/1
    [Authorize]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var adminUserId = GetRequiredAdminUserId();
        var post = await _context.BlogPosts
            .FirstOrDefaultAsync(b => b.Id == id && b.AdminUserId == adminUserId);
        if (post == null) return NotFound();

        return View(post);
    }

    // POST: /Blog/Edit/1
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BlogPost model, IFormFile? ImageFile)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid) return View(model);

        try
        {
            var adminUserId = GetRequiredAdminUserId();
            var post = await _context.BlogPosts
                .FirstOrDefaultAsync(b => b.Id == id && b.AdminUserId == adminUserId);
            if (post == null) return NotFound();

            post.Title = model.Title;
            post.Content = model.Content;

            if (ImageFile != null && ImageFile.Length > 0)
            {
                try
                {
                    var oldPublicId = CloudinaryService.ExtractPublicId(post.ImagePath);
                    if (!string.IsNullOrEmpty(oldPublicId))
                        await _cloudinary.DeleteImageAsync(oldPublicId);

                    var url = await _cloudinary.UploadImageAsync(ImageFile, "portfolio/blog");
                    if (!string.IsNullOrEmpty(url))
                        post.ImagePath = url;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("ImageFile", $"Lỗi upload ảnh: {ex.Message}");
                    return View(model);
                }
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Cập nhật bài viết thành công!";
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.BlogPosts.AnyAsync(b => b.Id == id && b.AdminUserId == GetRequiredAdminUserId()))
                return NotFound();
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: /Blog/Delete/1
    [Authorize]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var adminUserId = GetRequiredAdminUserId();
        var post = await _context.BlogPosts
            .FirstOrDefaultAsync(b => b.Id == id && b.AdminUserId == adminUserId);
        if (post == null) return NotFound();

        return View(post);
    }

    // POST: /Blog/Delete/1
    [Authorize]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var adminUserId = GetRequiredAdminUserId();
        var post = await _context.BlogPosts
            .FirstOrDefaultAsync(b => b.Id == id && b.AdminUserId == adminUserId);
        if (post != null)
        {
            var publicId = CloudinaryService.ExtractPublicId(post.ImagePath);
            if (!string.IsNullOrEmpty(publicId))
                await _cloudinary.DeleteImageAsync(publicId);

            _context.BlogPosts.Remove(post);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Xoá bài viết thành công!";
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
