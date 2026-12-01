using System.ComponentModel.DataAnnotations;

namespace InsecureStore.Models;

public class User
{
    public int UserId { get; set; }

    [Required]
    public string Email { get; set; } = string.Empty;

    // SECURITY ISSUE: plain-text password for demo purposes.
    [Required]
    public string Password { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public bool IsAdmin { get; set; }

    public List<Order> Orders { get; set; } = new();
}
