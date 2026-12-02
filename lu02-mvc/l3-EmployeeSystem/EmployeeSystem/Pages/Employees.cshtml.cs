using Microsoft.AspNetCore.Mvc.RazorPages;
using EmployeeSystem.Models;
using System.Text.Json;

namespace EmployeeSystem.Pages;

public class EmployeesModel : PageModel
{
    public List<Employee> Employees { get; set; } = new();

    public void OnGet()
    {
        var json = System.IO.File.ReadAllText("Data/employees.json");

        var data = JsonSerializer.Deserialize<EmployeeData>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        Employees = data?.Employees ?? new List<Employee>();
    }
}