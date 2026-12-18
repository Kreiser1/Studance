namespace Studance.Data.Parsers
{
	public sealed class ExcelParserOptions<T>
	{
		public required FileStream Source { get; init; }
		//public IReadOnlyDictionary<string, string>? Map { get; init; }
		public required Func<IReadOnlyList<string>, Task<T>> RowToObject { get; init; }
	}

	public sealed class ExcelParser<T> : IAsyncParser<T, ExcelParserOptions<T>>
	{
		public static IAsyncEnumerable<T> Parse(ExcelParserOptions<T> source)
		{

		}
	}
}
