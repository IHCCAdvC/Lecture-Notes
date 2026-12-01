using System.ComponentModel.DataAnnotations;

namespace InsecureStore.Models;

public class Product
{
    public int ProductId { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Range(0.01, 10000)]
    public decimal Price { get; set; }

    // SECURITY ISSUE: these fields should not be editable by regular users.
    public decimal InternalCost { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsAdminOnly { get; set; }
    public bool Discontinued { get; set; }

    public List<Review> Reviews { get; set; } = new();
}
