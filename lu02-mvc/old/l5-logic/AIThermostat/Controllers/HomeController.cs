using Microsoft.AspNetCore.Mvc;
using SmartHome.Models;

public class HomeController : Controller
{
    private static readonly Thermostat _house = new();

    public IActionResult Index() => View(_house);

    [HttpPost]
    public IActionResult SetTemp(int userTemp)
    {
        _house.TargetTemp = 72; //"Eco-Goal"
        _house.UserSetting = userTemp;

        // Logic: Is the user being wasteful?
        // If the difference is greater than 5 degrees, the AI overrides.
        int variance = Math.Abs(_house.TargetTemp - _house.UserSetting);

        if (variance <= 5)
        {
            _house.EnergyBill -= 10;
            _house.Feedback = $"Manual Mode: Staying at {userTemp}°. Efficiency is good.";
        }
        else
        {
            // AI OVERRIDE: User was too extreme (e.g., 60° or 85°)
            _house.AiSetting = _house.TargetTemp; // AI forces it to 72
            _house.EnergyBill += 100; // Penalty for trying to waste energy
            _house.Feedback = $"AI OVERRIDE: {userTemp}° is inefficient. Stupid Human";
        }

        return RedirectToAction("Index");
    }
}