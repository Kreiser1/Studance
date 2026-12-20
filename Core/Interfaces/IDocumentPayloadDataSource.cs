namespace Studance.Core.Interfaces
{
	public interface IDocumentPayloadDataSource
	{
		Task<IAsyncEnumerable<string[]>> GetAllAsync();
	}
}
