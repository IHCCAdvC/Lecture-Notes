using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeSystem.Controllers;

public class EmployeeController : Controller
{

    public IActionResult Index()
    {
        return View();
    }

}