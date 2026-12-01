
namespace VinylShelf.Core.Repositories;

using Microsoft.EntityFrameworkCore;
using VinylShelf.Core.Models;
using VinylShelf.Core.Data;
using VinylShelf.Core.Interfaces;

public class RecordRepository(VinylDbContext context) : IRecordRepository
{
    public async Task<IEnumerable<VinylRecord>> GetAllAsync() =>
        await context.Records.ToListAsync();

    public async Task<VinylRecord?> GetByIdAsync(Guid id) =>
        await context.Records.FindAsync(id);

    public async Task AddAsync(VinylRecord record)
    {
        await context.Records.AddAsync(record);
        await context.SaveChangesAsync();
    }
}