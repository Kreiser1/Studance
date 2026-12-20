using Studance.Core.Models;

namespace Studance.Core.Interfaces;

public interface IAttendanceDataSource
{ 
    Task<AttendanceReport> GetAsync();
}