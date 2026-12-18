using Studance.Data;
using Studance.Data.Parsers;


IAsyncEnumerable<User> users = ExcelParser<User>.ParseAsync(new ExcelParserOptions<User>
{
	SkipRows = 1,
	Source = File.Open("test.xlsx", FileMode.Open, FileAccess.Read, FileShare.Read),
	RowToObject = async (row) => new User(row[0], row[1], Convert.ToInt32(row[2]), row[3], Convert.ToInt32(row[4]))
});

await foreach (User user in users)
	Console.WriteLine(user);

record User(string Name, string? Surname, int Age, string Label, int Count);