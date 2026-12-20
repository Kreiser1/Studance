namespace Studance.Data.Parsers
{
	using System;
	using System.Collections.Generic;
	using System.Runtime;

	using Studance.Data;

	public sealed class TsvParserOptions<T>
	{
		public required Stream Source { get; init; }
		public required Func<IReadOnlyList<string>, Task<T?>> RowToObject { get; init; }
		public int SkipRows { get; init; } = 0;
		public char Separator = '\t';
	}

	public sealed class TsvParser<T> : IAsyncParser<T, TsvParserOptions<T>>
	{
		public static async IAsyncEnumerable<T> ParseAsync(TsvParserOptions<T> options)
		{
			if (options.SkipRows < 0)
				throw new InvalidOperationException("Число строк для пропуска должно быть больше или равно нулю.");

			int skipRows = options.SkipRows;

			await using IAsyncEnumerator<T> enumerator = EnumerateRows().GetAsyncEnumerator();

			while (true)
			{
				bool hasNext;

				try
				{
					hasNext = await enumerator.MoveNextAsync();
				}
				catch (Exception e)
				{
					throw e switch
					{
						IOException => new ParserException("Не удалось прочитать данные из файла.", e),
						_ => e
					};
				}

				if (!hasNext)
					yield break;

				yield return enumerator.Current;
			}

			async IAsyncEnumerable<T> EnumerateRows()
			{
				using StreamReader reader = new(options.Source);
				string? row;

				while ((row = await reader.ReadLineAsync()) is not null)
				{
					T? obj = await options.RowToObject(row.Split(options.Separator));

					if (obj is not null)
						yield return obj;
				}
			}
		}
	}
}
