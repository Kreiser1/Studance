using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Studance.Core.Interfaces;
using Studance.Core.Models.Mailing;

namespace Studance.Data.Services;

public sealed class TelegramMailingService : IMailingService
{
    private readonly HttpClient httpClient;
    private readonly string apiKey;
    private readonly JsonSerializerOptions jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public TelegramMailingService(
        HttpClient httpClient,
        string apiKey)
    {
        ArgumentNullException.ThrowIfNull(httpClient);

        if (string.IsNullOrWhiteSpace(apiKey))
            throw new ArgumentException("API-ключ не задан.", nameof(apiKey));

        this.httpClient = httpClient;
        this.apiKey = apiKey;
    }

    public async Task<IReadOnlyList<TelegramGroup>> GetGroupsAsync(
        CancellationToken cancellationToken = default)
    {
        using HttpRequestMessage request = new(
            HttpMethod.Get,
            "groups");

        AddAuthorization(request);

        using HttpResponseMessage response = await httpClient.SendAsync(
            request,
            cancellationToken);

        string responseContent = await response.Content.ReadAsStringAsync(
            cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw CreateApiException(response, responseContent);

        GroupsResponse? result = JsonSerializer.Deserialize<GroupsResponse>(
            responseContent,
            jsonOptions);

        return result?.Groups ?? [];
    }

    public async Task<MailingResult> SendAsync(
        IReadOnlyList<TelegramGroup> groups,
        IReadOnlyList<string> filePaths,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(groups);
        ArgumentNullException.ThrowIfNull(filePaths);

        if (groups.Count == 0)
            throw new ArgumentException("Не выбраны группы.", nameof(groups));

        if (filePaths.Count == 0)
            throw new ArgumentException("Не выбраны документы.", nameof(filePaths));

        foreach (string filePath in filePaths)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                throw new FileNotFoundException("Файл не найден.", filePath);
        }

        using MultipartFormDataContent content = new();

        string chatIds = JsonSerializer.Serialize(
            groups.Select(group => group.ChatId).Distinct());

        content.Add(
            new StringContent(chatIds, Encoding.UTF8, "application/json"),
            "chatIds");

        foreach (string filePath in filePaths)
        {
            ByteArrayContent fileContent = new(
                await File.ReadAllBytesAsync(filePath, cancellationToken));

            fileContent.Headers.ContentType =
                new MediaTypeHeaderValue("application/octet-stream");

            content.Add(
                fileContent,
                "files",
                Path.GetFileName(filePath));
        }

        using HttpRequestMessage request = new(
            HttpMethod.Post,
            "send")
        {
            Content = content
        };

        AddAuthorization(request);

        using HttpResponseMessage response = await httpClient.SendAsync(
            request,
            cancellationToken);

        string responseContent = await response.Content.ReadAsStringAsync(
            cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw CreateApiException(response, responseContent);

        SendResponse? result = JsonSerializer.Deserialize<SendResponse>(
            responseContent,
            jsonOptions);

        if (result is null)
            throw new InvalidOperationException(
                "Сервер вернул пустой или некорректный ответ.");

        IReadOnlyList<MailingFileResult> results =
            result.Results?.Select(item => new MailingFileResult
            {
                ChatId = item.ChatId,
                FileName = item.FileName,
                Success = item.Success,
                Error = item.Error
            }).ToArray() ?? [];

        return new MailingResult
        {
            Success = result.Success,
            RecipientCount = groups.Select(group => group.ChatId).Distinct().Count(),
            FileCount = filePaths.Count,
            Message = result.Success
                ? "Рассылка успешно завершена."
                : "Рассылка завершена с ошибками.",
            Results = results
        };
    }

    private void AddAuthorization(HttpRequestMessage request)
    {
        request.Headers.Add("X-API-Key", apiKey);
    }

    private static HttpRequestException CreateApiException(
        HttpResponseMessage response,
        string responseContent)
    {
        string message;

        try
        {
            using JsonDocument document = JsonDocument.Parse(responseContent);

            message = document.RootElement.TryGetProperty(
                "error",
                out JsonElement error)
                ? error.GetString() ?? response.ReasonPhrase ?? "Ошибка API."
                : response.ReasonPhrase ?? "Ошибка API.";
        }
        catch (JsonException)
        {
            message = string.IsNullOrWhiteSpace(responseContent)
                ? response.ReasonPhrase ?? "Ошибка API."
                : responseContent;
        }

        return new HttpRequestException(
            message,
            null,
            response.StatusCode);
    }

    private sealed class GroupsResponse
    {
        public List<TelegramGroup>? Groups { get; init; }
    }

    private sealed class SendResponse
    {
        public bool Success { get; init; }
        public List<SendItemResponse>? Results { get; init; }
    }

    private sealed class SendItemResponse
    {
        public long ChatId { get; init; }
        public string FileName { get; init; } = string.Empty;
        public bool Success { get; init; }
        public string? Error { get; init; }
    }
}
