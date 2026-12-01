# Employee System Razor Pages Example

<!-- Made by: Mitziu, Old Repo: https://github.com/IHCCAdvC/EmployeeSystemNET10 -->

The purpose of this example is to demonstrate how Razor Pages work and how data can be loaded from a JSON file and displayed on a webpage.

## Create the Project

Create a new Razor Pages project:

```bash
dotnet new webapp -o EmployeeSystem
cd EmployeeSystem
```

---

## Create the Employees Razor Page

Create a new Razor Page:

```bash
dotnet new page -o Pages -n Employees
```

This will create:

```text
Pages/
├── Employees.cshtml
└── Employees.cshtml.cs
```

---

## Create the Data Folder

Create a folder called `Data`.

Inside the folder create:

```text
Data/employees.json
```

Add the following sample data:

```json
{
    "employees": [
        {
            "id": 1,
            "name": "John Smith",
            "title": "Senior Developer",
            "department": "Engineering"
        },
        {
            "id": 2,
            "name": "Sarah Johnson",
            "title": "Project Manager",
            "department": "Operations"
        }
    ]
}
```

---

## Create the Models Folder

Create a folder called `Models`.

### Employee.cs

```csharp
namespace EmployeeSystem.Models;

public class Employee
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public string Title { get; set; } = "";

    public string Department { get; set; } = "";
}
```

### EmployeeData.cs

```csharp
namespace EmployeeSystem.Models;

public class EmployeeData
{
    public List<Employee> Employees { get; set; } = new();
}
```

---

## Update Employees.cshtml.cs

Replace the contents of `Employees.cshtml.cs` with:

```csharp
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
```

---

## Update Employees.cshtml

Replace the contents of `Employees.cshtml` with:

```cshtml
@page
@model EmployeeSystem.Pages.EmployeesModel

<h1>Employees</h1>

<table class="table">
    <thead>
        <tr>
            <th>ID</th>
            <th>Name</th>
            <th>Title</th>
            <th>Department</th>
        </tr>
    </thead>
    <tbody>
        @foreach (var employee in Model.Employees)
        {
            <tr>
                <td>@employee.Id</td>
                <td>@employee.Name</td>
                <td>@employee.Title</td>
                <td>@employee.Department</td>
            </tr>
        }
    </tbody>
</table>
```

---

## Run the Project

Start the application:

```bash
dotnet run
```

Navigate to:

```text
http://localhost:[PORT]/Employees
```

Example:

```text
http://localhost:5260/Employees
```

---

## Discussion

Unlike MVC applications, Razor Pages do not require controllers.

MVC:

```text
Browser
   ↓
Controller
   ↓
View
```

Razor Pages:

```text
Browser
   ↓
PageModel (.cshtml.cs)
   ↓
Page (.cshtml)
```

The PageModel loads the data and the Razor Page displays the data.
