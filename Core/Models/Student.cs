namespace Studance.Core.Models;

public sealed class Student
{
    public required string Email { get; set; } = string.Empty;
    
    public required string LastName { get; set; } = string.Empty;
    public required string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
}