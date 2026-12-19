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
                    StudentEmail = row[6] ?? string.Empty, // EMAIL студента
                    DisciplineCode = row[8] ?? string.Empty, // Код дисциплины
                    Group = row[7] ?? string.Empty, // Группа
                    CompletedLessonsGroup = ParseInt(row[15]), // Прошло пар (у группы)
                    Attendances = ParseInt(row[17]), // Кол-во присутствий
                    OnlineAttendances = ParseInt(row[18]), // Кол-во онлайн-присутствий
                    UnexcusedAbsences = ParseInt(row[22]), // Кол-во отсутствий без причины
                    ExcusedAbsences = ParseInt(row[23]), // Кол-во отсутствий по ув. причине
                    SickAbsences = ParseInt(row[24]), // Кол-во отсутствий по болезни
                    UnmarkedCompletedLessonsStudent = ParseInt(row[27]) // Не отмеченные прошедшие пары (у студента)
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