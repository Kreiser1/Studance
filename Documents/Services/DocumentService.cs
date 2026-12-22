namespace Studance.Documents.Services
{
	using System.IO.Compression;
	using System.Text;

	using DocumentFormat.OpenXml;
	using DocumentFormat.OpenXml.Wordprocessing;
	using DocumentFormat.OpenXml.Packaging;

	using Studance.Core.Interfaces;

	public sealed class DocumentService(IDocumentPayloadDataSource documentPayload, string templatePath) : IDocumentService
	{
		public async Task GenerateAsync(Stream output)
		{
			byte[] template = await File.ReadAllBytesAsync(templatePath);
			string baseFileName = System.IO.Path.GetFileNameWithoutExtension(templatePath);

			using ZipArchive archive = new(output, ZipArchiveMode.Create, leaveOpen: true);

			IAsyncEnumerable<string[]> rows = await documentPayload.GetAllAsync();

			Lock criticalSection = new();

			await Parallel.ForEachAsync(rows.Index(), new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount },
				async (entry, _) =>
				{
					var (index, row) = entry;

					using MemoryStream docStream = new();
					await docStream.WriteAsync(template);
					docStream.Position = 0;

					using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(docStream, isEditable: true))
						ReplacePlaceholdersInDocument(wordDoc, row);

					string entryName = $"{baseFileName}_{index + 1}.docx";

					lock (criticalSection)
					{
						ZipArchiveEntry zipEntry = archive.CreateEntry(entryName, CompressionLevel.SmallestSize);
						using Stream entryStream = zipEntry.Open();
						docStream.Position = 0;

						docStream.CopyTo(entryStream);
					}
				});
		}

		private static void ReplacePlaceholdersInDocument(WordprocessingDocument doc, string[] values)
		{
			MainDocumentPart? mainPart = doc.MainDocumentPart;
			if (mainPart?.Document?.Body is null || values.Length == 0)
				return;

			List<OpenXmlElement> roots = [mainPart.Document.Body];

			roots.AddRange(mainPart.HeaderParts.Where(headerPart => headerPart is not null).Select(headerPart => headerPart.Header)!);
			roots.AddRange(mainPart.FooterParts.Where(footerPart => footerPart is not null).Select(footerPart => footerPart.Footer)!);

			foreach (OpenXmlElement root in roots)
				foreach (Paragraph paragraph in root.Descendants<Paragraph>())
					ReplaceInParagraph(paragraph, values);
		}

		private static void ReplaceInParagraph(Paragraph paragraph, string[] values)
		{
			List<Text> textElements = paragraph.Descendants<Text>().ToList();
		
			if (textElements.Count == 0)
				return;

			bool hasPlaceholder = textElements.Any(textElement => textElement.Text.Contains('%'));

			if (!hasPlaceholder)
				return;

			for (int i = values.Length - 1; i >= 0; i--)
			{
				string placeholder = $"%{i + 1}%";
				string replacement = values[i];

				ReplaceTokenInTextElements(textElements, placeholder, replacement);
			}
		}

		private static void ReplaceTokenInTextElements(List<Text> textElements, string token, string replacement)
		{
			while (true)
			{
				StringBuilder stringBuilder = new();
				List<(Text Element, int CharIndex)> map = [];

				foreach (Text textElement in textElements)
				{
					string str = textElement.Text;

					for (int ch = 0; ch < str.Length; ch++)
					{
						stringBuilder.Append(str[ch]);
						map.Add((textElement, ch));
					}
				}

				string fullText = stringBuilder.ToString();
				int matchIndex = fullText.IndexOf(token, StringComparison.Ordinal);

				if (matchIndex < 0)
					break;

				var start = map[matchIndex];
				var end = map[matchIndex + token.Length - 1];

				if (start.Element == end.Element)
				{
					Text element = start.Element;

					element.Text = element.Text.Remove(start.CharIndex, token.Length)
									 .Insert(start.CharIndex, replacement);
					
					element.Space = SpaceProcessingModeValues.Preserve;
				}
				else
				{
					Text firstElement = start.Element;
					firstElement.Text = firstElement.Text[..start.CharIndex] + replacement;
					firstElement.Space = SpaceProcessingModeValues.Preserve;

					int firstIndex = textElements.IndexOf(firstElement);
					int lastIndex = textElements.IndexOf(end.Element);

					for (int index = firstIndex + 1; index < lastIndex; index++)
						textElements[index].Text = string.Empty;

					Text lastEl = end.Element;
					lastEl.Text = lastEl.Text[(end.CharIndex + 1)..];
					lastEl.Space = SpaceProcessingModeValues.Preserve;
				}
			}
		}
	}
}
