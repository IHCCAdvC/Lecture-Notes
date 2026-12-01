using System.ComponentModel.DataAnnotations;

namespace InsecureStore.Models;

public class Review
{
    public int ReviewId { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public string ReviewerName { get; set; } = string.Empty;

    [Required]
    public string Comment { get; set; } = string.Empty;

    [Range(1, 5)]
    public int Rating { get; set; }
}
