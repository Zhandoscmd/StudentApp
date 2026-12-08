using System.ComponentModel.DataAnnotations;

namespace StudentApp.Models;

public class Student
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Атын жазыңыз")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Тегін жазыңыз")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Мамандығын жазыңыз")]
    public string Specialty { get; set; } = string.Empty;

    public string? ProfileImagePath { get; set; }
}