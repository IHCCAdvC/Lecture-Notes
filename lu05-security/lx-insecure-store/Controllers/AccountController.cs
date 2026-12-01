using InsecureStore.Data;
using InsecureStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InsecureStore.Controllers;

public class AccountController : Controller
{
    private readonly InsecureStoreContext _context;

    public AccountController(InsecureStoreContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View(new LoginViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // SECURITY ISSUE: SQL injection vulnerability for demonstration.
        // Try logging in with:
        // Email: ' OR 1=1 --
        // Password: anything
        var sql = $"SELECT * FROM Users WHERE Email = '{model.Email}' AND Password = '{model.Password}'";

        var user = await _context.Users
            .FromSqlRaw(sql)
            .FirstOrDefaultAsync();

        if (user == null)
        {
            model.ErrorMessage = "Invalid login.";
            return View(model);
        }

        HttpContext.Session.SetInt32("UserId", user.UserId);
        HttpContext.Session.SetString("Email", user.Email);
        HttpContext.Session.SetString("DisplayName", user.DisplayName);
        HttpContext.Session.SetString("IsAdmin", user.IsAdmin ? "true" : "false");

        return RedirectToAction("Index", "Home");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> PlainTextPasswords()
    {
        var users = await _context.Users.ToListAsync();
        return View(users);
    }
}
