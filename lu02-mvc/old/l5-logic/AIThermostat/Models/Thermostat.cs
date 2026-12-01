namespace SmartHome.Models;

public class Thermostat
{
    public int EnergyBill { get; set; } = 500;
    public int TargetTemp { get; set; }
    public int UserSetting { get; set; }
    public int AiSetting { get; set; }
    public string Feedback { get; set; } = "System Online. Waiting for adjustment.";
}