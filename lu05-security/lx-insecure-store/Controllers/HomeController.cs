using Microsoft.AspNetCore.Mvc;

namespace InsecureStore.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
