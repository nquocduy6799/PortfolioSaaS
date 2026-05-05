using Microsoft.AspNetCore.Mvc;
using PortfolioSaaS.Data;
using PortfolioSaaS.Models;

namespace PortfolioSaaS.Controllers;

public class ContactController : Controller
{
    private readonly ApplicationDbContext _context;

    public ContactController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Contact
    public IActionResult Index()
    {
        return View();
    }

    // POST: /Contact
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ContactMessage model)
    {
        if (!ModelState.IsValid)
            return View(model);

        model.CreatedAt = DateTime.UtcNow;
        _context.ContactMessages.Add(model);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Tin nhắn đã được gửi thành công! Cảm ơn bạn.";
        return RedirectToAction(nameof(Index));
    }
}
