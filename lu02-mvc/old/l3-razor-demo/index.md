# Employee System Example

Point of this example is to show off Razor pages and navigate though pages via links.

## Create the Project

In a folder where you want your project use the following command to create your project.

```bash
dotnet new mvc -o EmployeeSystem
```

## NuGet Packages

You will need to download all the required dependencies for this project. Rider **MIGHT** install them for you but to make sure use the NuGet CLI tool called "dotnet".

```bash
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package System.Text.Json
dotnet add package Microsoft.VisualStudio.Web.CodeGeneration.Design
dotnet add package Microsoft.EntityFrameworkCore.Tools
```

## Model/ Scaffold /DB

Nope, Just focusing on Razor today.

We will need some json data for `Data/employees.json`.

```json
{
    "employees": [
        {
            "id": 1,
            "name": "John Smith",
            "title": "Senior Developer",
            "department": "Engineering"
        } //etc...
    ]
}
```

## Employee Razor Page

Make a new razor page called `Employees`.

```bash
dotnet new page -o Views/Employee -n Index
```

Build out a page that reads in the JSON data and loads it into a table.

## Build a controller

While we don't need our controller to do really anything we at least need it to serve the page.

```csharp
public class EmployeeController : Controller
{

    public IActionResult Index()
    {
        return View();
    }

}
```

## Run the Project

```bash
dotnet run
```

Go to: http://localhost:[Port]/Employee
