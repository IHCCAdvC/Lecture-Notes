using InsecureStore.Data;
using InsecureStore.Models;
using Microsoft.AspNetCore.Mvc;

namespace InsecureStore.Controllers;

public class ReviewsController : Controller
{
    private readonly InsecureStoreContext _context;

    public ReviewsController(InsecureStoreContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Create(Review review)
    {
        // SECURITY ISSUE: No anti-forgery token and very weak validation.
        if (!ModelState.IsValid)
        {
            return RedirectToAction("Details", "Products", new { id = review.ProductId });
        }

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        return RedirectToAction("Details", "Products", new { id = review.ProductId });
    }
}
