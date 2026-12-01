using System.ComponentModel.DataAnnotations;


namespace PersonMVC.Models;

public class Student
{
    public Guid Id { get; set; }

    [Required]
    [StringLength(60, MinimumLength = 3)]
    public string Name { get; set; }

    [Required]
    [Range(10000000, 99999999, 
        ErrorMessage = "Value must be 8 numbers long.")]
    [Display(Name = "Student ID")]
    public int StudentId { get; set; }

    [Required]
    [RegularExpression("^(Primary School|Secondary School|Post Secondary)$",
        ErrorMessage = "Student type must be Primary School, Secondary School, or Post Secondary")]
    [Display(Name = "Education Level")]
    public string StudentType { get; set; }
}