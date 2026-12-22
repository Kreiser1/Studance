namespace Studance.Core.Interfaces
{
	public interface IDocumentService
	{
		Task GenerateAsync(Stream output);
	}
}
