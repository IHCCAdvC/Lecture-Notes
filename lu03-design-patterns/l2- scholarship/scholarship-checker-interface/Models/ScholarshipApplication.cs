using System.ComponentModel.DataAnnotations;

namespace ScholarshipChecker.Models;

public class ScholarshipApplication
{

    public int Id {get; set;}

    [Required]
    [Display(Name = "Student Name")]
    public string StudentName {get; set;} = "";

    [Range(0.0, 4.0)]
    public double GPA {get; set;}

    [Range(0, 200)]
    [Display(Name = "Credits Completed")]
    public int CreditsCompleted {get; set;}
    [Display(Name = "Has Disciplinary Record")]
    public bool HasDisciplinaryRecord {get; set;}
    public string? Decision {get;set;}
}