namespace VinylShelf.Core.Models;

public class VinylRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Artist { get; set; } = string.Empty;
    public int ReleaseYear { get; set; }
    public Genre Genre { get; set; }

    // Fun metadata for our logic later
    public int RuntimeMinutes { get; set; }
    public bool IsLimitedEdition { get; set; }
    public DateTime DateAdded { get; set; } = DateTime.UtcNow;

    // We can use this for the Svelte UI to show "New" badges
    public bool IsNewArrival => (DateTime.UtcNow - DateAdded).TotalDays < 7;
}