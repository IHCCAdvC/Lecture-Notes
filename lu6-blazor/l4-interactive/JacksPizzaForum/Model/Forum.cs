using System.ComponentModel.DataAnnotations;

namespace JacksPizzaForum.Model;

public class Forum
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(40)]
    public string Name { get; set; }

    [Required]
    [StringLength(150)]
    public string Description { get; set; }

    public List<Post> Posts { get; set; }
    
    public Forum()
    {
        Posts = [];
    }
}