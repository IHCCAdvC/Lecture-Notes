namespace VinylShelf.Core.Interfaces;

using Core.Models;

public interface IRecordRepository
{
    Task<IEnumerable<VinylRecord>> GetAllAsync();
    Task<VinylRecord?> GetByIdAsync(Guid id);
    Task AddAsync(VinylRecord record);
}