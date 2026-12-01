using InsecureStore.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InsecureStore.Controllers;

public class AdminController : Controller
{
    private readonly InsecureStoreContext _context;

    public AdminController(InsecureStoreContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        // SECURITY ISSUE: No authorization. Anyone can view this page.
        ViewBag.Products = await _context.Products.ToListAsync();
        ViewBag.Users = await _context.Users.ToListAsync();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> DeleteUser(int id)
    {
        // SECURITY ISSUE: Anyone can post to this endpoint.
        var user = await _context.Users.FindAsync(id);
        if (user != null)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
