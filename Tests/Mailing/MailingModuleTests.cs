using Studance.Core.Models.Mailing;
using Studance.Data.Parsers;

namespace Studance.Data.Tests;

public sealed class RecipientParserTests
{
    private readonly RecipientParser _parser = new();

    [Fact]
    public async Task ParseAsync_ValidRecipients_ReturnsNormalizedRecipients()
    {
        string input = """
            @ivan_petrov
            maria_student
            +79991234567
            """;

        await using MemoryStream stream = new(
            System.Text.Encoding.UTF8.GetBytes(input));

        RecipientParseResult result = await _parser.ParseAsync(stream);

        Assert.Equal(3, result.Recipients.Count);
        Assert.Empty(result.Errors);

        Assert.Equal("ivan_petrov", result.Recipients[0].Value);
        Assert.Equal(RecipientType.TelegramUsername, result.Recipients[0].Type);

        Assert.Equal("maria_student", result.Recipients[1].Value);
        Assert.Equal(RecipientType.TelegramUsername, result.Recipients[1].Type);

        Assert.Equal("+79991234567", result.Recipients[2].Value);
        Assert.Equal(RecipientType.PhoneNumber, result.Recipients[2].Type);
    }

    [Fact]
    public async Task ParseAsync_EmptyLines_IgnoresThem()
    {
        string input = """
            @ivan_petrov

            +79991234567

            """;

        await using MemoryStream stream = new(
            System.Text.Encoding.UTF8.GetBytes(input));

        RecipientParseResult result = await _parser.ParseAsync(stream);

        Assert.Equal(2, result.Recipients.Count);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task ParseAsync_InvalidRecipients_ReturnsErrorsWithLineNumbers()
    {
        string input = """
            @ivan_petrov
            @abc
            79991234567
            +123
            """;

        await using MemoryStream stream = new(
            System.Text.Encoding.UTF8.GetBytes(input));

        RecipientParseResult result = await _parser.ParseAsync(stream);

        Assert.Single(result.Recipients);
        Assert.Equal(3, result.Errors.Count);

        Assert.Equal(2, result.Errors[0].LineNumber);
        Assert.Equal(3, result.Errors[1].LineNumber);
        Assert.Equal(4, result.Errors[2].LineNumber);
    }

    [Fact]
    public async Task ParseAsync_DuplicateRecipients_KeepsFirstOccurrence()
    {
        string input = """
            @ivan_petrov
            ivan_petrov
            +79991234567
            +79991234567
            """;

        await using MemoryStream stream = new(
            System.Text.Encoding.UTF8.GetBytes(input));

        RecipientParseResult result = await _parser.ParseAsync(stream);

        Assert.Equal(2, result.Recipients.Count);
        Assert.Equal("ivan_petrov", result.Recipients[0].Value);
        Assert.Equal("+79991234567", result.Recipients[1].Value);
    }
}