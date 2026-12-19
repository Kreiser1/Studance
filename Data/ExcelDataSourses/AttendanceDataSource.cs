using Core.Interfaces;
using Core.Models;
using Studance.Data.Parsers;

namespace Data.ExcelDataSourses;

public class AttendanceDataSource : IAttendanceDataSource
{
    public async Task<IReadOnlyList<AttendanceSnapshot>> GetAllAsync()
    {
        IAsyncEnumerable<AttendanceSnapshot> result = ExcelParser<AttendanceSnapshot>.ParseAsync(_options);
        List<AttendanceSnapshot> snapshots = new();

        await foreach (AttendanceSnapshot item in result)
            snapshots.Add(item);
        
        return snapshots;
    }
    private readonly ExcelParserOptions<AttendanceSnapshot> _options = new ExcelParserOptions<AttendanceSnapshot>
    {
        SkipRows = 3,
        Source = File.Open("attendance-14.12.26_18-02.xlsx", FileMode.Open, FileAccess.Read, FileShare.Read),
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

            static int ParseInt(string? s)
                => int.TryParse(s, out var v) ? v : 0;
        }
    };
}