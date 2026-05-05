using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioSaaS.Data;
using PortfolioSaaS.Models;
using PortfolioSaaS.Services;
using System.Security.Claims;

namespace PortfolioSaaS.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ICloudinaryService _cloudinary;

    public HomeController(ApplicationDbContext context, ICloudinaryService cloudinary)
    {
        _context = context;
        _cloudinary = cloudinary;
    }

    // GET: /
    public async Task<IActionResult> Index()
    {
        var adminUserId = GetCurrentAdminUserId();
        var profileQuery = _context.UserProfiles.AsQueryable();
        var projectQuery = _context.Projects.AsQueryable();
        var postQuery = _context.BlogPosts.AsQueryable();

        if (adminUserId.HasValue)
        {
            profileQuery = profileQuery.Where(u => u.AdminUserId == adminUserId.Value);
            projectQuery = projectQuery.Where(p => p.AdminUserId == adminUserId.Value);
            postQuery = postQuery.Where(b => b.AdminUserId == adminUserId.Value);
        }

        ViewBag.Profile = await profileQuery.OrderBy(u => u.Id).FirstOrDefaultAsync();
        ViewBag.Projects = await projectQuery.OrderBy(p => p.Id).Take(3).ToListAsync();
        ViewBag.Posts = await postQuery.OrderByDescending(b => b.CreatedAt).Take(3).ToListAsync();
        return View();
    }

    // GET: /Home/About
    [Authorize]
    public async Task<IActionResult> About()
    {
        var adminUserId = GetRequiredAdminUserId();
        var profile = await _context.UserProfiles
            .OrderBy(u => u.Id)
            .FirstOrDefaultAsync(u => u.AdminUserId == adminUserId);
        if (profile == null)
        {
            profile = await EnsureDefaultProfileAsync(adminUserId);
            return RedirectToAction(nameof(EditAbout));
        }

        ViewBag.WorkExperiences = await _context.WorkExperiences
            .Where(w => w.AdminUserId == adminUserId)
            .OrderBy(w => w.SortOrder)
            .ThenByDescending(w => w.Year)
            .ToListAsync();

        return View(profile);
    }

    // GET: /Home/EditAbout
    [Authorize]
    public async Task<IActionResult> EditAbout()
    {
        var adminUserId = GetRequiredAdminUserId();
        var profile = await _context.UserProfiles
            .OrderBy(u => u.Id)
            .FirstOrDefaultAsync(u => u.AdminUserId == adminUserId);
        if (profile == null)
            profile = await EnsureDefaultProfileAsync(adminUserId);

        var vm = new EditAboutViewModel
        {
            Id = profile.Id,
            FullName = profile.FullName,
            Title = profile.Title,
            ShortBio = profile.ShortBio,
            Description = profile.Description,
            Skills = profile.Skills,
            Location = profile.Location,
            Email = profile.Email,
            GitHubUrl = profile.GitHubUrl,
            LinkedInUrl = profile.LinkedInUrl,
            YearsOfExperience = profile.YearsOfExperience,
            ProjectsCompleted = profile.ProjectsCompleted,
            ExperienceTimeline = profile.ExperienceTimeline,
            Education = profile.Education,
            CurrentAvatarPath = profile.AvatarPath,
        };
        return View(vm);
    }

    // POST: /Home/EditAbout
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditAbout(EditAboutViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            // Khôi phục CurrentAvatarPath từ DB nếu hidden field bị mất
            if (string.IsNullOrEmpty(vm.CurrentAvatarPath))
            {
                var adminUserId = GetRequiredAdminUserId();
                var existing = await _context.UserProfiles.AsNoTracking()
                    .OrderBy(u => u.Id)
                    .FirstOrDefaultAsync(u => u.AdminUserId == adminUserId);
                vm.CurrentAvatarPath = existing?.AvatarPath;
            }
            TempData["Error"] = "Vui lòng kiểm tra lại các trường bắt buộc.";
            return View(vm);
        }

        try
        {
            var adminUserId = GetRequiredAdminUserId();
            var profile = await _context.UserProfiles
                .FirstOrDefaultAsync(u => u.Id == vm.Id && u.AdminUserId == adminUserId);
            if (profile == null) return NotFound();

            // Cập nhật các trường text
            profile.FullName      = vm.FullName ?? string.Empty;
            profile.Title         = vm.Title ?? string.Empty;
            profile.ShortBio      = vm.ShortBio ?? string.Empty;
            profile.Description   = vm.Description ?? string.Empty;
            profile.Skills        = vm.Skills ?? string.Empty;
            profile.Location      = vm.Location ?? string.Empty;
            profile.Email         = vm.Email ?? string.Empty;
            profile.GitHubUrl     = vm.GitHubUrl ?? string.Empty;
            profile.LinkedInUrl   = vm.LinkedInUrl ?? string.Empty;
            profile.YearsOfExperience  = vm.YearsOfExperience;
            profile.ProjectsCompleted  = vm.ProjectsCompleted;
            profile.ExperienceTimeline = vm.ExperienceTimeline ?? string.Empty;
            profile.Education          = vm.Education ?? string.Empty;

            // Upload ảnh mới lên Cloudinary nếu có
            if (vm.AvatarFile != null && vm.AvatarFile.Length > 0)
            {
                // Xoá ảnh cũ trên Cloudinary
                var oldPublicId = CloudinaryService.ExtractPublicId(profile.AvatarPath);
                if (!string.IsNullOrEmpty(oldPublicId))
                    await _cloudinary.DeleteImageAsync(oldPublicId);

                // Upload ảnh mới
                var newUrl = await _cloudinary.UploadImageAsync(vm.AvatarFile, "portfolio/avatars");
                if (!string.IsNullOrEmpty(newUrl))
                    profile.AvatarPath = newUrl;
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Hồ sơ đã được cập nhật thành công!";
            return RedirectToAction(nameof(About));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(vm.AvatarFile), ex.Message);
            TempData["Error"] = $"Lỗi khi tải ảnh: {ex.Message}";
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Đã xảy ra lỗi khi lưu: {ex.Message}";
        }

        // Khôi phục avatar path khi có lỗi
        if (string.IsNullOrEmpty(vm.CurrentAvatarPath))
        {
            var adminUserId = GetRequiredAdminUserId();
            var existing = await _context.UserProfiles.AsNoTracking()
                .OrderBy(u => u.Id)
                .FirstOrDefaultAsync(u => u.AdminUserId == adminUserId);
            vm.CurrentAvatarPath = existing?.AvatarPath;
        }
        return View(vm);
    }

    // POST: /Home/DeleteAvatar — Xoá ảnh đại diện (AJAX hoặc form)
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAvatar()
    {
        var adminUserId = GetRequiredAdminUserId();
        var profile = await _context.UserProfiles
            .OrderBy(u => u.Id)
            .FirstOrDefaultAsync(u => u.AdminUserId == adminUserId);
        if (profile == null) return NotFound();

        var publicId = CloudinaryService.ExtractPublicId(profile.AvatarPath);
        if (!string.IsNullOrEmpty(publicId))
            await _cloudinary.DeleteImageAsync(publicId);

        profile.AvatarPath = string.Empty;
        await _context.SaveChangesAsync();

        TempData["Success"] = "Ảnh đại diện đã được xoá.";
        return RedirectToAction(nameof(EditAbout));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private int? GetCurrentAdminUserId()
    {
        var idValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(idValue, out var id) ? id : null;
    }

    private int GetRequiredAdminUserId()
    {
        return GetCurrentAdminUserId() ?? throw new InvalidOperationException("Admin user id is missing from the login session.");
    }

    private async Task<UserProfile> EnsureDefaultProfileAsync(int adminUserId)
    {
        var profile = new UserProfile
        {
            AdminUserId = adminUserId,
            FullName = "Tên của bạn",
            Title = "Chức danh",
            ShortBio = "",
            Description = "",
            Skills = "",
        };
        _context.UserProfiles.Add(profile);
        await _context.SaveChangesAsync();
        return profile;
    }
}
