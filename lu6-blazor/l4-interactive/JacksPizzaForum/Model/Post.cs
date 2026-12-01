using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JacksPizzaForum.Model;

public class Post
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; }

    [Required]
    public string Body { get; set; }

    [Required]
    public DateTime CreatedDate { get; set; }

    [Required]
    [StringLength(50)]
    public string PosterName { get; set; }

    [StringLength(200)]
    public string ImageUrl { get; set; }

    [Required]
    public int ForumId { get; set; }

    [ForeignKey(nameof(ForumId))]
    public virtual Forum Forum { get; set; }
}