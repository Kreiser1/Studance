namespace Studance.Messages
{
	/// <summary>
	/// TODO:
	/// Имплементировать чтение из DB_FILE бота.
	/// </summary>

	public static class MessageStatus
	{
		public const string New = "new";
		public const string Read = "read";
		public const string Archived = "archived";
	}

	public sealed class Message
	{
		public required int Id { get; init; }
		public required int UserId { get; init; }
		public required string GroupName { get; init; }
		public required string Text { get; init; }
		public required DateTime CreatedAt { get; init; }
		public required string Status { get; set; }
	}
}
