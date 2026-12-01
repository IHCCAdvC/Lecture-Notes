using System.ComponentModel.DataAnnotations;

namespace PersonMVC.Models;

public class Person
{
    public Guid Id { get; set; }

    [Required]
    [StringLength(60, MinimumLength = 3)]
    public required string Name { get; set; }

    [Range(1, 100)]
    public int Age { get; set; }

    public Student? Student { get; set; }
}