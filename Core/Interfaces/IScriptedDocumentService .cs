namespace Studance.Core.Interfaces
{
	public interface IScriptedDocumentService
	{
		Task ExecuteAsync(string scriptPath, string input, string templatePath, string outputPath);
	}
}
