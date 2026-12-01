# Person Example

<!-- Where I got this example from: https://github.com/IHCCAdvC/PersonMVC -->

We ran though the Model -> Scaffold -> Migrate process using MS tutorials.
But this is a custom example that we will build that uses more then one model and shows how to use the same database for multiple models.

## Part 1

### Building the Project

```bash
dotnet new mvc -n PersonMVC
cd PersonMVC
```

### NuGet Fun

Install the scaffold tool and add the NuGet packages.

```bash
# dotnet tool uninstall --global dotnet-ef
# dotnet tool install --global dotnet-ef
dotnet tool install --global Microsoft.dotnet-scaffold
# Had to pin the versions
dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.0.3
dotnet add package Microsoft.EntityFrameworkCore.SQLite --version 10.0.3
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.3
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 10.0.3
```

### Add Model `Person`

Build a new file called `Person.cs` with a new class as follows.

```csharp
using System.ComponentModel.DataAnnotations;

namespace PersonMVC.Models;

public class Person
{
    public Guid Id { get; set; }

    [Required]
    [StringLength(60, MinimumLength = 3)]
    public required string Name { get; set; }

    [Range(1, 100)]
    public int Age { get; set; }
}
```

### Scaffold `PersonController`

Run `dotnet scaffold` and follow the prompts to create an MVC controller with views.

```bash
# This will take a LONG time first run
dotnet scaffold
```

- Pick `MVC`
- Pick `MVC Controller with views, using Entity Framework (CRUD) (dotnet-scaffold)`
- Pick `PersonMVC` project
- Pick the `Person` model
- Name the controller `PersonController`,
- With Views: "Yes"
- Use `PersonMVCContext` as the data context, and choose SQLite.

### Add DB Context

In your `Program.cs` file, add the following to configure the database context.
Just before the `var app = builder.Build();` line, add the following code:

```csharp
builder.Services.AddDbContext<PersonMVCContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("PersonMVCContext") ?? throw new InvalidOperationException("Connection string 'PersonMVCContext' not found.")));
```

### Migrate DB

Run the following to build DB.

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

Now run your project and go to the `/Person` page. You should be able to add, edit, and delete people.

### Add link

Go to [`_layout.cshtml`](PersonMVC/Views/Shared/_Layout.cshtml) and add a link to new Person page.

## Person Example Part 2

Add a new model to expand the project. The project must grow!

### New Model

Create a new model for `Student` make sure to include appropriate [DataAnnotations](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations?view=net-9.0):

- Include ID (use randomly generated unique key id --> Guid) - no rules needed
- Student Name (String Length rules)
- StudentID (must be 7 digits) different from the Guid id.
- Student Type use regular expression for the following values
    - "Primary School", "Secondary School" , and "Post Secondary"

```csharp
using System.ComponentModel.DataAnnotations;

namespace PersonMVC.Models;

public class Student
{
    public Guid Id { get; set; }

    public Guid PersonId { get; set; }
    public Person Person { get; set; } = null!;

    [Required]
    [Range(10000000, 99999999,
        ErrorMessage = "Value must be 8 numbers long.")]
    [Display(Name = "Student ID")]
    public int StudentId { get; set; }

    [Required]
    [EnumDataType(typeof(StudentType))]
    [Display(Name = "Education Level")]
    public StudentType StudentType { get; set; }
}

public enum StudentType
{
    [Display(Name = "Primary School")]
    PrimarySchool,
    [Display(Name = "Secondary School")]
    SecondarySchool,
    [Display(Name = "Post Secondary")]
    PostSecondary
}
```

Update the `Person` model to include a navigation property for the `Student` model.

```csharp
public class Person
{
    // .. existing properties ...
    public Student? Student { get; set; }
}
```

### Scaffolding Again

Run `dotnet scaffold` and follow the prompts to create another MVC controller with views using Entity Framework (CRUD). Select the `Student` model, name the controller `StudentController`, use the existing data context, and choose SQLite.

```bash
dotnet scaffold
```

- Pick `MVC`
- Pick `MVC Controller with views, using Entity Framework (CRUD) (dotnet-scaffold)`
- Pick the `PersonMVC` project
- Pick the `Student` model
- Name the controller `StudentController`
- With Views: "Yes"
- Type in `PersonMVCContext` as the data context, and choose SQLite.

### Updating the DBContext

Add our new Model to the `PersonMVCContext` class.

```csharp
public DbSet<PersonMVC.Models.Student> Student { get; set; } = default!;
```

### Migrations

Run the following commands to run another migration to update our database to follow our model.
Yes this does mean you will have **ONE** databases with **TWO** tables.

```bash
dotnet ef migrations add studentCreate
dotnet ef database update
```

## UI

The scaffolded Create page asks for a `PersonId` and a `Person` object. Instead, we can
let the user select an existing person and an education level.
So we would have to do heavy customization of the scaffolded Create page. Instead, we will leave it in this state.

## If You Want to Customize the Create Page

In [`StudentController.cs`](PersonMVC/Controllers/StudentController.cs), add this using:

```csharp
using Microsoft.AspNetCore.Mvc.Rendering;
```

Replace the GET and POST `Create` actions with:

```csharp
public async Task<IActionResult> Create()
{
    ViewBag.People = new SelectList(await _context.Person
        .Where(p => p.Student == null).ToListAsync(), "Id", "Name");
    return View();
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create([Bind("PersonId,StudentId,StudentType")] Student student)
{
    ModelState.Remove(nameof(student.Person));
    if (!await _context.Person.AnyAsync(p => p.Id == student.PersonId && p.Student == null))
    {
        ModelState.AddModelError(nameof(student.PersonId), "Select a person who is not already a student.");
    }

    if (ModelState.IsValid)
    {
        _context.Add(student);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    ViewBag.People = new SelectList(await _context.Person
        .Where(p => p.Student == null).ToListAsync(), "Id", "Name");
    return View(student);
}
```

The dropdown contains people who are not already students.

### Update the Create view

Replace [`Views/Student/Create.cshtml`](PersonMVC/Views/Student/Create.cshtml) with:

```cshtml
@model PersonMVC.Models.Student

@{
    ViewData["Title"] = "Create";
}

<h1>Create</h1>

<h4>Student</h4>
<hr />
<div class="row">
    <div class="col-md-4">
        <form asp-action="Create">
            <div asp-validation-summary="ModelOnly" class="text-danger"></div>

            <div class="form-group">
                <label asp-for="PersonId" class="control-label"></label>
                <select asp-for="PersonId" asp-items="ViewBag.People" class="form-control">
                    <option value="">Select a person</option>
                </select>
                <span asp-validation-for="PersonId" class="text-danger"></span>
            </div>

            <div class="form-group">
                <label asp-for="StudentId" class="control-label"></label>
                <input asp-for="StudentId" class="form-control" />
                <span asp-validation-for="StudentId" class="text-danger"></span>
            </div>

            <div class="form-group">
                <label asp-for="StudentType" class="control-label"></label>
                <select asp-for="StudentType" class="form-control">
                    <option value="">Select an education level</option>
                    <option value="@StudentType.PrimarySchool">Primary School</option>
                    <option value="@StudentType.SecondarySchool">Secondary School</option>
                    <option value="@StudentType.PostSecondary">Post Secondary</option>
                </select>
                <span asp-validation-for="StudentType" class="text-danger"></span>
            </div>
            <div class="form-group">
                <input type="submit" value="Create" class="btn btn-primary" />
            </div>
        </form>
    </div>
</div>

<div>
    <a asp-action="Index">Back to List</a>
</div>

@section Scripts {
    @{await Html.RenderPartialAsync("_ValidationScriptsPartial");}
}
```
