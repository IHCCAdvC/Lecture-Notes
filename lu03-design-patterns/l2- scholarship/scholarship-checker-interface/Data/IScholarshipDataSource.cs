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
