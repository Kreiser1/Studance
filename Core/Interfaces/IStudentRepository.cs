using Core.Models;

namespace Core.Interfaces;

public interface IStudentRepository
{
    Task<IReadOnlyList<Student>> GetByGroupAsync(IEnumerable<AttendanceSnapshot> table, string group);
}