using System.Globalization;
using System.Text;
using ExcelDataReader;
using Studance.Core.Interfaces;
using Studance.Core.Models;
using Studance.Data.Parsers;

namespace Studance.Data.ExcelDataSourses;

public class AttendanceDataSource(string filePath) : IAttendanceDataSource
{
    static AttendanceDataSource() { Encoding.RegisterProvider(CodePagesEncodingProvider.Instance); }
    public async Task<AttendanceReport> GetAsync()
    {
        DateTime reportDate = ReadReportDate();
        
        await using FileStream stream = File.OpenRead(filePath); 
        ExcelParserOptions<AttendanceSnapshot> options = new ExcelParserOptions<AttendanceSnapshot>
        {
            SkipRows = 3,
            Source = stream,
            RowToObject = row =>
            {
                AttendanceSnapshot snapshot = new()
                {
                    Id = Guid.NewGuid(),
                    StudentLastName = row[3] ?? string.Empty,
                    StudentFirstName = row[4] ?? string.Empty,
                    StudentMiddleName = row[5] ?? string.Empty,
                    StudentEmail = row[6] ?? string.Empty, 
                    DisciplineCode = row[8] ?? string.Empty, 
                    DisciplineName = row[9] ?? string.Empty,
                    Group = row[7] ?? string.Empty, 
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
                return Task.FromResult<AttendanceSnapshot?>(snapshot);
            }
        };
        List<AttendanceSnapshot> snapshots = new();

        await foreach (AttendanceSnapshot item in ExcelParser<AttendanceSnapshot>.ParseAsync(options))
            snapshots.Add(item);

        return new()
        {
            Snapshots = snapshots,
            ReportDate = DateOnly.FromDateTime(reportDate),
        };
    }

    private DateTime ReadReportDate()
    {
        using FileStream stream = File.OpenRead(filePath);
        using IExcelDataReader reader = ExcelReaderFactory.CreateReader(stream);

        if (!reader.Read())
            throw new InvalidDataException("Excel-файл пуст.");

        string? value = reader.GetValue(1)?.ToString();
        
        if (!DateTime.TryParseExact(value, "dd.MM.yyyy HH:mm", 
                CultureInfo.InvariantCulture, DateTimeStyles.None,
                out DateTime reportDate))
        {
            throw new InvalidDataException(
                $"Некорректная дата выгрузки в ячейке B1: '{value}'.");
        }
        return reportDate;
    }

    private static int ParseInt(string? value)
        => int.TryParse(value, out int result) && result >= 0
            ? result : 0;
}