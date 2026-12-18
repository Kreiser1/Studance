namespace Studance.Data
{
	internal interface IParser<TResult, TSource>
	{
		static abstract IEnumerable<TResult> Parse(TSource source);
	}

	internal interface IAsyncParser<TResult, TSource>
	{
		static abstract IAsyncEnumerable<TResult> ParseAsync(TSource source);
	}

	public class ParserException : Exception
	{
		public ParserException() : base() { }
		public ParserException(string? message) : base(message) { }
		public ParserException(string? message, Exception? innerException) : base(message, innerException) { }
	}
}
