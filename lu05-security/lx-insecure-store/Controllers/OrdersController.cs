using InsecureStore.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InsecureStore.Controllers;

public class OrdersController : Controller
{
    private readonly InsecureStoreContext _context;

    public OrdersController(InsecureStoreContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        // SECURITY ISSUE: Everyone can see all orders.
        var orders = await _context.Orders.Include(o => o.User).ToListAsync();
        return View(orders);
    }

    public async Task<IActionResult> Details(int id)
    {
        // SECURITY ISSUE: Broken object-level authorization.
        // A user can change the id in the URL and view another user's order.
        var order = await _context.Orders
            .Include(o => o.User)
            .FirstOrDefaultAsync(o => o.OrderId == id);

        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }
}
