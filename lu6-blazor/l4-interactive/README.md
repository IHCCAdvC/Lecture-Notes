# JacksPizzaForum

<!-- TODO change example to use new scaffolding tool -->
<!-- Where I got this example from: https://github.com/IHCCAdvC/JacksPizzaForum -->

## Create the Project

```bash
dotnet new blazor -o JacksPizzaForum
```

NuGet

```bash
dotnet tool install --global dotnet-aspnet-codegenerator
dotnet tool install --global dotnet-ef
dotnet add package Microsoft.EntityFrameworkCore.SQLite
dotnet add package Microsoft.VisualStudio.Web.CodeGeneration.Design
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore
#dotnet add package Microsoft.EntityFrameworkCore.SqlServer
```

Migration

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

[//]: # 'TODO add ability to create Fourms and posts'
[//]: # 'TODO add image to fourm and posts'
[//]: # 'TODO Update Style to be more like Jacks Pizza'
