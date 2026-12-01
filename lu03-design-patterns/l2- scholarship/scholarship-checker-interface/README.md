# Interfaces & Dependency Injection

<!-- Where I got this example from: https://github.com/IHCCAdvC/scholarship-checker-interface -->

---

### NuGet Fun

Make sure ef is installed

```bash
Make sure ef is installed
```

Add all the NuGet Packages

```bash
dotnet tool uninstall --global dotnet-aspnet-codegenerator
dotnet tool install --global dotnet-aspnet-codegenerator
dotnet tool uninstall --global dotnet-ef
dotnet tool install --global dotnet-ef
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.EntityFrameworkCore.SQLite
dotnet add package Microsoft.VisualStudio.Web.CodeGeneration.Design
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools
```

---

## Create IScholarshipDataSource

Create this file:

```text
Data/IScholarshipDataSource.cs
```

Add:

```csharp
using ScholarshipChecker.Models;

namespace ScholarshipChecker.Data;

public interface IScholarshipDataSource
{
    Task<List<ScholarshipApplication>> GetAllAsync();

    Task<ScholarshipApplication?> GetByIdAsync(int id);

    Task AddAsync(ScholarshipApplication application);

    Task UpdateAsync(ScholarshipApplication application);

    Task DeleteAsync(int id);

    bool Exists(int id);
}
```

---

## Create ScholarshipDbContextDataSource

Create this file:

```text
Data/ScholarshipDbContextDataSource.cs
```

Add:

```csharp
using Microsoft.EntityFrameworkCore;
using ScholarshipChecker.Models;

namespace ScholarshipChecker.Data;

public class ScholarshipDbContextDataSource : IScholarshipDataSource
{
    private readonly ScholarshipCheckerContext _context;

    public ScholarshipDbContextDataSource(
        ScholarshipCheckerContext context)
    {
        _context = context;
    }

    public async Task<List<ScholarshipApplication>> GetAllAsync()
    {
        return await _context.ScholarshipApplication.ToListAsync();
    }

    public async Task<ScholarshipApplication?> GetByIdAsync(int id)
    {
        return await _context.ScholarshipApplication
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task AddAsync(
        ScholarshipApplication application)
    {
        _context.Add(application);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(
        ScholarshipApplication application)
    {
        _context.Update(application);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var application =
            await _context.ScholarshipApplication.FindAsync(id);

        if (application != null)
        {
            _context.ScholarshipApplication.Remove(application);
            await _context.SaveChangesAsync();
        }
    }

    public bool Exists(int id)
    {
        return _context.ScholarshipApplication
            .Any(a => a.Id == id);
    }
}
```
