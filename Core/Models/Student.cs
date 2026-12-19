namespace Studance.Core.Models;

public sealed class Student
{
    public required string Email { get; set; }
    
    public required string LastName { get; set; }
    public required string FirstName { get; set; }
    public string? MiddleName { get; set; }
}