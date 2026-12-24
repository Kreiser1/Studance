using Studance.Core.Interfaces;
using Studance.Core.Models;

namespace Studance.Core.Services;

public class StudentService(IAttendanceDataSource dataSource)
{
    internal Task<AttendanceReport> GetReportAsync()
    {
        return dataSource.GetAsync();
    }

    public async Task<List<Student>> GetStudentsByGroupAsync(string group)
    {
        if (string.IsNullOrWhiteSpace(group))
            throw new ArgumentException("Группа не указана.");

        AttendanceReport table = await dataSource.GetAsync();

        return table.Snapshots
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