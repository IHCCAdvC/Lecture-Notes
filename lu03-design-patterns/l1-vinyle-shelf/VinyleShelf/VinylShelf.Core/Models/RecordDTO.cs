namespace VinylShelf.Core.Models;

public record RecordDto(
    Guid Id,
    string Title,
    string Artist,
    string GenreName,
    int ReleaseYear,
    bool IsNewArrival
);