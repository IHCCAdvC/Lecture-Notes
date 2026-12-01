# Person Example

<!-- Where I got this example from: https://github.com/IHCCAdvC/PersonMVC -->

We ran though the Model -> Scaffold -> Migrate process using MS tutorials.
But this is a custom example that we will build that uses more then one model and shows how to use the same database for multiple models.

## Part 1

## Building the Project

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
dotnet add package Microsoft.EntityFrameworkCore.Design
# Had to pin the SQLite version
dotnet add package Microsoft.EntityFrameworkCore.SQLite --version 10.0.3
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools
```

### Add Model `Person`

Build a new file called `Person.cs` with a new class as follows.

```csharp
using System.ComponentModel.DataAnnotations;

namespace PersonMVC.Models;

public class Person
{
    public Guid PersonId { get; set; }

    [Required]
    [StringLength(60, MinimumLength = 3)]
    public string Name { get; set; }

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

Go to [`_layout.cshtml`](../Views/Shared/_Layout.cshtml) and add a link to new Person page.

## Person Example Part 2

Add a new model and expand the project. The project must grow!

## New Model

Create a new model for `Student` make sure to include appropriate [DataAnnotations](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations?view=net-9.0):

- Include ID (use randomly generated unique key id --> Guid) - no rules needed
- Student Name (String Length rules)
- StudentID (must be 7 digits) different from the Guid id.
- Student Type use regular expression for the following values
    - "Primary School", "Secondary School" , and "Post Secondary"

```csharp
public class Student
{
    public Guid Id { get; set; }

    [Required]
    [StringLength(60, MinimumLength = 3)]
    public string Name { get; set; }

    [Required]
    [Range(10000000, 99999999,
        ErrorMessage = "Value must be 8 numbers long.")]
    [Display(Name = "Student ID")]
    public int StudentId { get; set; }

    [Required]
    [RegularExpression("^(Primary School|Secondary School|Post Secondary)$",
        ErrorMessage = "Student type must be Primary School, Secondary School, or Post Secondary")]
    [Display(Name = "Education Level")]
    public string StudentType { get; set; }
}
```

## Scaffolding

Run `dotnet scaffold` and follow the prompts to create another MVC controller with views using Entity Framework (CRUD). Select the `Student` model, name the controller `StudentController`, use the existing data context, and choose SQLite.

```bash
dotnet scaffold
```

- Add a controller `StudentController` with using scaffolding.
- Add new views for your student controller to use.
- Use the existing data context `PersonMVCContext`.
- Use the same sqlite db.

## Migrations

Run the following commands to run another migration to update our database to follow our model.
Yes this does mean you will have **ONE** databases with **TWO** tables.

```bash
dotnet ef migrations add studentCreate
dotnet ef database update
```

## UI

Finally, update the navbar to go to your student index page.
Go to [`_layout.cshtml`](../Views/Shared/_Layout.cshtml) and add a link to new Student page.

## Getting Finished project working

If you are trying to run the complete example you might need to build the DB on your local.
Delete migrations folder. Run the following commands.

```bash
dotnet ef migrations add Init
dotnet ef database update
```
