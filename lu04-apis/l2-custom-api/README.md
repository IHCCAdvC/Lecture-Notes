# Create a web API with ASP.NET Core and MongoDB

<!-- Where I got this example from: https://github.com/IHCCAdvC/TeamPulse -->

## Create Project

```bash
dotnet new webapi -o TeamPulse --use-controllers
```

## NuGet

```bash
dotnet add package MongoDB.Driver
dotnet add package Microsoft.VisualStudio.Web.CodeGeneration.Design
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package Microsoft.AspNetCore.OpenApi
dotnet add package Scalar.AspNetCore

# You might need some global tools
dotnet tool uninstall -g dotnet-aspnet-codegenerator
dotnet tool install -g dotnet-aspnet-codegenerator
dotnet tool update -g dotnet-aspnet-codegenerator
```

## Model

Add Models folder create the `ticket` model.
You will also need an Enum converter class called `StatusConverter`.

## Config Project to use MongoDB

Add the following database configuration values to `appsettings.json`:

```json
{
    "TeamPulseDatabase": {
        "ConnectionString": "mongodb://localhost:27017",
        "DatabaseName": "TeamPulse",
        "CollectionName": "Tickets"
    },
    "Logging": {
        "LogLevel": {
            "Default": "Information",
            "Microsoft.AspNetCore": "Warning"
        }
    },
    "AllowedHosts": "*"
}
```

Build MongoDb called `TeamPulse` and `Tickets`. Y

Add a `TeamPulseDataBaseSettings` class to the Models directory with the following code:

```csharp
public class TeamPulseDataBaseSettings
{
    public string ConnectionString { get; set; } = null!;

    public string DatabaseName { get; set; } = null!;

    public string CollectionName { get; set; } = null!;
}
```

Add the following code to `Program.cs` below the builder where the comment is:

```csharp
// Add services to the container.
builder.Services.Configure<TeamPulseDataBaseSettings>(
builder.Configuration.GetSection("TeamPulseDatabase"));

builder.Services.AddSingleton<TicketService>();
```

## Scaffold

Nope Build it by hand, Build the DbContext, Service, and Controller by hand.

- Build out the `ITicketService.cs` and `TicketService.cs`
- Skip the DbContext :)
- Build out the `TicketsController.cs`.

## Seeding

## Tests the API

Build out the [http]() tests in the `Tests` folder.

# Font End

Build a Next.js app that allows the user to create, update, and update the status of the Tickets.
Build a folder called `FrontEnd` and build the front end in that.
