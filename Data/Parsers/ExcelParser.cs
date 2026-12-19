namespace Studance.Data.Parsers
{
	using System.Text;

	using ExcelDataReader;
	using ExcelDataReader.Exceptions;

	public sealed class ExcelParserOptions<T>
	{
		public required FileStream Source { get; init; }
		//public IReadOnlyDictionary<string, string>? Map { get; init; }
		public required Func<IReadOnlyList<string?>, Task<T?>> RowToObject { get; init; }
		public int SkipRows { get; init; } = 0;
	}

	public sealed class ExcelParser<T> : IAsyncParser<T, ExcelParserOptions<T>>
	{
		static ExcelParser()
		{
			Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
		}

		public static async IAsyncEnumerable<T> ParseAsync(ExcelParserOptions<T> options)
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
						InvalidPasswordException => new ParserException("Файл требует пароль.", e),
						HeaderException or ExcelReaderException => new ParserException("Файл не поддерживается или повреждён.", e),
						_ => e
					};
				}

				if (!hasNext)
					yield break;

				yield return enumerator.Current;
			}

			async IAsyncEnumerable<T> EnumerateRows()
			{
				using IExcelDataReader reader = ExcelReaderFactory.CreateReader(options.Source, new ExcelReaderConfiguration
				{
					LeaveOpen = true
				});

				while (reader.Read())
				{
					if (skipRows-- > 0)
						continue;

					string?[] row = new string?[reader.FieldCount];

					for (int i = 0; i < row.Length; i++)
						row[i] = reader.GetValue(i)?.ToString();

					T? obj = await options.RowToObject(row);

					if (obj is not null)
						yield return obj;
				}
			}
		}

	}
}
