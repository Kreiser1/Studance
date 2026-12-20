using Studance.Core.Interfaces;
using Studance.Data.DocumentPayloadDataSources;
using Studance.Documents.Services;

await using FileStream payload = File.Open("нагрузка.txt",
	FileMode.Open, FileAccess.Read, FileShare.Read);

await using FileStream output = File.Open("output.zip",
	FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.Read);

IDocumentService documentService = new DocumentService(
	new DocumentPayloadDataSource(payload),
	"template.docx"
);

await documentService.GenerateAsync(output);
