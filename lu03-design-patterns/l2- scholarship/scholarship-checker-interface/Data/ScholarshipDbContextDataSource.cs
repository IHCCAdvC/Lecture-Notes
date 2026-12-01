using Microsoft.EntityFrameworkCore;
using ScholarshipChecker.Models;

namespace ScholarshipChecker.Data;

// TODO: This is broken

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
                .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task AddAsync(ScholarshipApplication application)
    {
        _context.Add(application);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(ScholarshipApplication application)
    {
        throw new NotImplementedException();
    }
    public async Task DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }


}

