using System.Net;
using System.Text;
using Studance.Core.Models.Mailing;
using Studance.Data.Services;

namespace Studance.Data.Tests;

public sealed class TelegramMailingServiceTests
{
    [Fact]
    public async Task GetGroupsAsync_ValidResponse_ReturnsGroups()
    {
        HttpRequestMessage? capturedRequest = null;

        using HttpClient client = CreateClient((request, _) =>
        {
            capturedRequest = request;

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """
                    {
                        "groups": [
                            {
                                "chatId": -5074425660,
                                "groupName": "Zoo",
                                "chatTitle": "Zoo"
                            }
                        ]
                    }
                    """,
                    Encoding.UTF8,
                    "application/json")
            });
        });

        TelegramMailingService service = new(client, "test-api-key");

        IReadOnlyList<TelegramGroup> groups =
            await service.GetGroupsAsync();

        Assert.Single(groups);
        Assert.Equal(-5074425660, groups[0].ChatId);
        Assert.Equal("Zoo", groups[0].GroupName);
        Assert.Equal("Zoo", groups[0].ChatTitle);
        Assert.Equal("test-api-key", capturedRequest!.Headers.GetValues("X-API-Key").Single());
    }

    [Fact]
    public async Task GetGroupsAsync_Unauthorized_ThrowsHttpRequestException()
    {
        using HttpClient client = CreateClient((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.Unauthorized)
            {
                Content = new StringContent(
                    """{"error":"Нет доступа."}""",
                    Encoding.UTF8,
                    "application/json")
            }));

        TelegramMailingService service = new(client, "invalid-key");

        HttpRequestException exception =
            await Assert.ThrowsAsync<HttpRequestException>(
                () => service.GetGroupsAsync());

        Assert.Equal(HttpStatusCode.Unauthorized, exception.StatusCode);
        Assert.Equal("Нет доступа.", exception.Message);
    }

    [Fact]
    public async Task SendAsync_ValidData_SendsMultipartAndReturnsResult()
    {
        string filePath = Path.Combine(
            Path.GetTempPath(),
            $"{Guid.NewGuid()}_document.txt");
        await File.WriteAllTextAsync(filePath, "Тестовый документ");

        string? requestBody = null;
        string? apiKey = null;

        using HttpClient client = CreateClient(async (request, cancellationToken) =>
        {
            apiKey = request.Headers.GetValues("X-API-Key").Single();
            requestBody = await request.Content!.ReadAsStringAsync(cancellationToken);

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """
                    {
                        "success": true,
                        "results": [
                            {
                                "chatId": -5074425660,
                                "fileName": "document.txt",
                                "success": true
                            }
                        ]
                    }
                    """,
                    Encoding.UTF8,
                    "application/json")
            };
        });

        try
        {
            TelegramMailingService service = new(client, "test-api-key");

            List<TelegramGroup> groups =
            [
                new TelegramGroup
                {
                    ChatId = -5074425660,
                    GroupName = "Zoo",
                    ChatTitle = "Zoo"
                }
            ];

            MailingResult result = await service.SendAsync(
                groups,
                [filePath]);

            Assert.True(result.Success);
            Assert.Equal(1, result.RecipientCount);
            Assert.Equal(1, result.FileCount);
            Assert.Single(result.Results);
            Assert.True(result.Results[0].Success);
            Assert.Equal("document.txt", result.Results[0].FileName);
            Assert.Equal(-5074425660, result.Results[0].ChatId);
            Assert.Equal("test-api-key", apiKey);
            Assert.Contains("-5074425660", requestBody);
            Assert.Contains("document.txt", requestBody);
            Assert.Contains("Тестовый документ", requestBody);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public async Task SendAsync_PartialFailure_ReturnsFailedFileResult()
    {
        string filePath = Path.GetTempFileName();

        using HttpClient client = CreateClient((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """
                    {
                        "success": false,
                        "results": [
                            {
                                "chatId": -5074425660,
                                "fileName": "document.txt",
                                "success": false,
                                "error": "Forbidden"
                            }
                        ]
                    }
                    """,
                    Encoding.UTF8,
                    "application/json")
            }));

        try
        {
            TelegramMailingService service = new(client, "test-api-key");

            MailingResult result = await service.SendAsync(
                [
                    new TelegramGroup
                    {
                        ChatId = -5074425660,
                        GroupName = "Zoo",
                        ChatTitle = "Zoo"
                    }
                ],
                [filePath]);

            Assert.False(result.Success);
            Assert.Single(result.Results);
            Assert.False(result.Results[0].Success);
            Assert.Equal("Forbidden", result.Results[0].Error);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public async Task SendAsync_EmptyGroups_ThrowsArgumentException()
    {
        using HttpClient client = CreateClient((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)));

        TelegramMailingService service = new(client, "test-api-key");

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.SendAsync([], ["document.txt"]));
    }

    private static HttpClient CreateClient(
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler)
    {
        return new HttpClient(new TestHttpMessageHandler(handler))
        {
            BaseAddress = new Uri("http://localhost/")
        };
    }

    private sealed class TestHttpMessageHandler(
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            return handler(request, cancellationToken);
        }
    }
}
