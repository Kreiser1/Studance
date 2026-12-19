using Studance.Core.Models;

namespace Studance.Core.Interfaces;

public interface IStudentRepository
{
    Task<IReadOnlyList<Student>> GetByGroupAsync(IEnumerable<AttendanceSnapshot> table, string group);
}