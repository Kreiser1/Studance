using Studance.Core.Interfaces;
using Studance.Core.Models;
using Studance.Data.Parsers;

namespace Studance.Data.ExcelDataSourses;

public class AttendanceDataSource(string filePath) : IAttendanceDataSource
{
    public async Task<IReadOnlyList<AttendanceSnapshot>> GetAllAsync()
    {
        await using FileStream stream = File.OpenRead(filePath); 
        ExcelParserOptions<AttendanceSnapshot> options = new ExcelParserOptions<AttendanceSnapshot>
        {
            SkipRows = 3,
            Source = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.Read),
            RowToObject = async (row) =>
            {
                return new AttendanceSnapshot
                {
                    Id = Guid.NewGuid(),
                    StudentLastName = row[3] ?? string.Empty,
                    StudentFirstName = row[4] ?? string.Empty,
                    StudentMiddleName = row[5] ?? string.Empty,
                    StudentEmail = row[6] ?? string.Empty, 
                    DisciplineCode = row[8] ?? string.Empty, 
                    DisciplineName = row[9] ?? string.Empty,
                    Group = row[7] ?? string.Empty, // Группа
                    CompletedLessonsGroup = ParseInt(row[15]), 
                    Attendances = ParseInt(row[17]), 
                    OnlineAttendances = ParseInt(row[18]), 
                    OnlineAttendancesWithoutPermission = ParseInt(row[19]), 
                    UnexcusedAbsences = ParseInt(row[22]), 
                    ExcusedAbsences = ParseInt(row[23]), 
                    SickAbsences = ParseInt(row[24]), 
                    IndividualStudyPlanAbsences = ParseInt(row[25]),
                    UnmarkedCompletedLessonsStudent = ParseInt(row[27])
                };
            }
        };
        List<AttendanceSnapshot> snapshots = new();

        await foreach (AttendanceSnapshot item in ExcelParser<AttendanceSnapshot>.ParseAsync(options))
            snapshots.Add(item);

        return snapshots;
    }
    static int ParseInt(string? s)
        => int.TryParse(s, out var v) ? v : 0;
}