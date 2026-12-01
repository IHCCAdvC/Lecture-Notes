namespace VinylShelf.Core.Services;

using Core.Interfaces;
using Core.Models;

public class RecordService(IRecordRepository repository)
{
    public async Task<IEnumerable<RecordDto>> GetModernClassicsAsync()
    {
        var all = await repository.GetAllAsync();

        // "Modern Classic" is a Rock record released after 2000
        return all
            .Where(r => r.ReleaseYear > 2000 && (r.Genre == Genre.Rock))
            .Select(r => new RecordDto(
                r.Id, r.Title, r.Artist, r.Genre.ToString(), r.ReleaseYear, r.IsNewArrival
            ));
    }

    public async Task<IEnumerable<RecordDto>> GetAllRecordsAsync()
    {
        var records = await repository.GetAllAsync();
        return records.Select(r => new RecordDto(
            r.Id, r.Title, r.Artist, r.Genre.ToString(), r.ReleaseYear, r.IsNewArrival
        ));
    }

    public async Task<RecordDto?> GetRandomRecordAsync()
    {
        var allRecords = await repository.GetAllAsync();

        if (!allRecords.Any()) return null;

        var random = new Random();
        var randomRecord = allRecords.ElementAt(random.Next(allRecords.Count()));

        return new RecordDto(
            randomRecord.Id,
            randomRecord.Title,
            randomRecord.Artist,
            randomRecord.Genre.ToString(),
            randomRecord.ReleaseYear,
            randomRecord.IsNewArrival
        );
    }
}