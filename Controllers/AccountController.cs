using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioSaaS.Data;
using PortfolioSaaS.Models;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace PortfolioSaaS.Controllers;

public class AccountController : Controller
{
    private readonly ApplicationDbContext _context;

    public AccountController(ApplicationDbContext context)
    {
        _context = context;
    }

    // ────────────────────────── HELPERS ──────────────────────────

    private static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes).ToLower();
    }

    // ────────────────────────── LOGIN ──────────────────────────

    // GET: /Account/Login
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    // POST: /Account/Login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
            return View(model);

        var hashed = HashPassword(model.Password);
        var user = await _context.AdminUsers
            .FirstOrDefaultAsync(u => u.Username == model.Username && u.PasswordHash == hashed);

        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Tên đăng nhập hoặc mật khẩu không đúng.");
            return View(model);
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, "Admin"),
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var authProperties = new AuthenticationProperties
        {
            IsPersistent = model.RememberMe,
            ExpiresUtc = model.RememberMe
                ? DateTimeOffset.UtcNow.AddDays(14)
                : DateTimeOffset.UtcNow.AddHours(8),
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity),
            authProperties);

        TempData["Success"] = $"Chào mừng trở lại, {user.Username}!";

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction("Index", "Home");
    }

    // ────────────────────────── REGISTER ──────────────────────────

    // GET: /Account/Register
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        return View();
    }

    // POST: /Account/Register
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        // Kiểm tra username đã tồn tại chưa
        var exists = await _context.AdminUsers
            .AnyAsync(u => u.Username.ToLower() == model.Username.ToLower());

        if (exists)
        {
            ModelState.AddModelError(nameof(model.Username), "Tên đăng nhập này đã được sử dụng.");
            return View(model);
        }

        var newUser = new AdminUser
        {
            Username = model.Username.Trim(),
            PasswordHash = HashPassword(model.Password),
            CreatedAt = DateTime.UtcNow,
        };

        _context.AdminUsers.Add(newUser);
        await _context.SaveChangesAsync();

        _context.UserProfiles.Add(new UserProfile
        {
            AdminUserId = newUser.Id,
            FullName = model.Username.Trim(),
            Title = "Chá»©c danh",
            ShortBio = "",
            Description = "",
            Skills = "",
        });
        await _context.SaveChangesAsync();

        TempData["Success"] = "Đăng ký thành công! Hãy đăng nhập để tiếp tục.";
        return RedirectToAction(nameof(Login));
    }

    // ────────────────────────── LOGOUT ──────────────────────────

    // POST: /Account/Logout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["Success"] = "Bạn đã đăng xuất thành công.";
        return RedirectToAction("Index", "Home");
    }

    // GET: /Account/AccessDenied
    public IActionResult AccessDenied()
    {
        return View();
    }
}
