using Studance.Core.Interfaces;
using Studance.Data.DocumentPayloadDataSources;
using Studance.Documents.Services;

await using FileStream payload = File.Open("нагрузка.txt",
	FileMode.Open, FileAccess.Read, FileShare.Read);

DocumentPayloadDataSource dataSource = new(payload);

IScriptedDocumentService documentService = new ScriptedDocumentService();

await documentService.ExecuteAsync(
	"script.py", 
	string.Join(Environment.NewLine, (await (await dataSource.GetAllAsync()).ToListAsync()).Select(row => 
		string.Join("\t", row))),
	"template.docx",
	"output.zip"
);