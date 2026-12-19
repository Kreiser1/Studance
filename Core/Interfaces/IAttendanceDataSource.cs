using Core.Models;

namespace Core.Interfaces;

public interface IAttendanceDataSource
{ 
    Task<IReadOnlyList<AttendanceSnapshot>> GetAllAsync();
}