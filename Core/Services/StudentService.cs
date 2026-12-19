using Core.Interfaces;
using Core.Models;

namespace Core.Services;

public class StudentService(IAttendanceDataSource dataSource)
{
    public async Task<IReadOnlyList<Student>> GetStudentsByGroupAsync(string group)
    {
        if (string.IsNullOrWhiteSpace(group))
            throw new ArgumentException("Группа не указана.");

        IReadOnlyList<AttendanceSnapshot> table = await dataSource.GetAllAsync();

        return table
            .Where(row => row.Group == group)
            .GroupBy(row => row.StudentEmail)
            .Select(g =>
            {
                AttendanceSnapshot row = g.First();

                return new Student
                {
                    Email = row.StudentEmail,
                    FirstName = row.StudentFirstName,
                    LastName = row.StudentLastName,
                    MiddleName = row.StudentMiddleName
                };
            })
            .ToList();
    }
}