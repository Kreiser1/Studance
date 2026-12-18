namespace Studance.Data
{
	internal interface IParser<TResult, TSource>
	{
		static abstract IEnumerable<TResult> Parse(TSource source);
	}

	internal interface IAsyncParser<TResult, TSource>
	{
		static abstract IAsyncEnumerable<TResult> Parse(TSource source);
	}
}
