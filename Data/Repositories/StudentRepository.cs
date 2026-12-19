using Studance.Core.Interfaces;
using Studance.Core.Models;

namespace Studance.Data.Repositories;

public class StudentRepository : IStudentRepository
{
    public async Task<IReadOnlyList<Student>> GetByGroupAsync(IEnumerable<AttendanceSnapshot> table, string group)
    {
        List<Student> groupStudents = new();
        foreach (var row in table)
        {
            if (row.Group == group)
            {
                if (groupStudents.FirstOrDefault(student => student.Email == row.StudentEmail) != null) 
                    continue;
                groupStudents.Add(new()
                {
                    Email = row.StudentEmail,
                    FirstName = row.StudentFirstName,
                    LastName = row.StudentLastName,
                    MiddleName = row.StudentMiddleName,
                });
            }
        }
        return groupStudents;
    }
}