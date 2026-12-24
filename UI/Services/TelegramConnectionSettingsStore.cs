using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Studance.UI.Services;

public sealed class TelegramConnectionSettingsStore
{
    private static readonly string SettingsDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Studance");

    private static readonly string SettingsPath = Path.Combine(
        SettingsDirectory,
        "connection.dat");

    public void Save(string apiUrl, string apiKey)
    {
        if (string.IsNullOrWhiteSpace(apiUrl))
            throw new ArgumentException("Адрес API не задан.", nameof(apiUrl));

        if (string.IsNullOrWhiteSpace(apiKey))
            throw new ArgumentException("API-ключ не задан.", nameof(apiKey));

        ConnectionSettings settings = new()
        {
            ApiUrl = apiUrl.Trim(),
            ApiKey = apiKey.Trim()
        };

        byte[] plainData = JsonSerializer.SerializeToUtf8Bytes(settings);
        byte[] encryptedData = ProtectedData.Protect(
            plainData,
            null,
            DataProtectionScope.CurrentUser);

        Directory.CreateDirectory(SettingsDirectory);
        File.WriteAllBytes(SettingsPath, encryptedData);
    }

    public ConnectionSettings? Load()
    {
        if (!File.Exists(SettingsPath))
            return null;

        byte[] encryptedData = File.ReadAllBytes(SettingsPath);
        byte[] plainData = ProtectedData.Unprotect(
            encryptedData,
            null,
            DataProtectionScope.CurrentUser);

        return JsonSerializer.Deserialize<ConnectionSettings>(plainData);
    }

    public void Delete()
    {
        if (File.Exists(SettingsPath))
            File.Delete(SettingsPath);
    }
}

public sealed class ConnectionSettings
{
    public string ApiUrl { get; init; } = "http://127.0.0.1:8765/";

    public string ApiKey { get; init; } = string.Empty;
}
