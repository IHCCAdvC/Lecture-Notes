using System.ComponentModel.DataAnnotations;

namespace PersonMVC.Models;

public class Student
{
    public Guid Id { get; set; }

    public Guid PersonId { get; set; }
    public Person Person { get; set; } = null!;

    [Required]
    [Range(10000000, 99999999,
        ErrorMessage = "Value must be 8 numbers long.")]
    [Display(Name = "Student ID")]
    public int StudentId { get; set; }

    [Required]
    [EnumDataType(typeof(StudentType))]
    [Display(Name = "Education Level")]
    public StudentType StudentType { get; set; }
}

public enum StudentType
{
    PrimarySchool,
    SecondarySchool,
    PostSecondary
}