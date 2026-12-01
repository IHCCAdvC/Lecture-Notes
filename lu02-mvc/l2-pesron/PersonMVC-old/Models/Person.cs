using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PersonMVC.Models;

public class Person
{
    public Guid PersonId { get; set; }
    
    [Required]
    [StringLength(60, MinimumLength = 3)]
    public string Name { get; set; }
    
    [Range(1, 100)]
    public int Age { get; set; }
}
