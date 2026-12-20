namespace Studance.Data.DocumentPayloadDataSources
{
	using System;
	using System.Collections.Generic;
	using System.Text;

	using Studance.Core.Interfaces;
	using Studance.Data.Parsers;

	public sealed class DocumentPayloadDataSource(Stream stream) : IDocumentPayloadDataSource
	{
		public async Task<IAsyncEnumerable<string[]>> GetAllAsync() =>
			TsvParser<string[]>.ParseAsync(new TsvParserOptions<string[]>
			{
				Source = stream,
				RowToObject = async (row) =>
					row.ToArray()
			});
	}
}
