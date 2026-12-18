namespace Studance.Core.Models;

public class Student
{
    public string Email { get; set; } = string.Empty;
    
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
}