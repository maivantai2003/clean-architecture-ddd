using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Ai.Application.Abstractions.Storage;
using Microsoft.Extensions.Options;

namespace Ai.Infrastructure.Storage;

public sealed class CloudinaryFileStorage(
    HttpClient httpClient,
    IOptions<CloudinaryOptions> options)
    : IFileStorage
{
    public async Task<StoredFile> UploadAsync(
        Stream content,
        string fileName,
        string contentType,
        CancellationToken cancellationToken)
    {
        var settings = GetSettings();
        var safeFileName = Path.GetFileName(fileName.Replace('\\', '/'));
        var publicId =
            $"ai-documents/{Guid.NewGuid():N}{Path.GetExtension(safeFileName).ToLowerInvariant()}";
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            .ToString(CultureInfo.InvariantCulture);

        using var form = new MultipartFormDataContent();
        form.Add(new StringContent(settings.ApiKey), "api_key");
        form.Add(new StringContent(timestamp), "timestamp");
        form.Add(new StringContent(publicId), "public_id");
        form.Add(new StringContent("authenticated"), "access_mode");
        form.Add(new StringContent(Sign(
            $"access_mode=authenticated&public_id={publicId}&timestamp={timestamp}",
            settings.ApiSecret)), "signature");

        var fileContent = new StreamContent(content);
        fileContent.Headers.ContentType =
            new System.Net.Http.Headers.MediaTypeHeaderValue(contentType);
        form.Add(fileContent, "file", safeFileName);

        using var response = await httpClient.PostAsync(
            $"https://api.cloudinary.com/v1_1/{Uri.EscapeDataString(settings.CloudName)}/raw/upload",
            form,
            cancellationToken);

        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Cloudinary upload failed with status {(int)response.StatusCode}.",
                null,
                response.StatusCode);
        }

        using var responseJson = JsonDocument.Parse(responseBody);
        var returnedId = responseJson.RootElement.GetProperty("public_id").GetString();
        if (string.IsNullOrWhiteSpace(returnedId))
        {
            throw new InvalidOperationException(
                "Cloudinary response did not contain the uploaded file identifier.");
        }

        return new StoredFile(returnedId);
    }

    public async Task DeleteAsync(
        string key,
        CancellationToken cancellationToken)
    {
        var settings = GetSettings();
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            .ToString(CultureInfo.InvariantCulture);

        using var form = new MultipartFormDataContent
        {
            { new StringContent(settings.ApiKey), "api_key" },
            { new StringContent(timestamp), "timestamp" },
            { new StringContent(key), "public_id" },
            {
                new StringContent(Sign(
                    $"public_id={key}&timestamp={timestamp}",
                    settings.ApiSecret)),
                "signature"
            }
        };

        using var response = await httpClient.PostAsync(
            $"https://api.cloudinary.com/v1_1/{Uri.EscapeDataString(settings.CloudName)}/raw/destroy",
            form,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Cloudinary delete failed with status {(int)response.StatusCode}.",
                null,
                response.StatusCode);
        }
    }

    private CloudinaryOptions GetSettings()
    {
        var settings = options.Value;
        if (string.IsNullOrWhiteSpace(settings.CloudName) ||
            string.IsNullOrWhiteSpace(settings.ApiKey) ||
            string.IsNullOrWhiteSpace(settings.ApiSecret))
        {
            throw new InvalidOperationException(
                "Cloudinary configuration is required for document uploads.");
        }

        return settings;
    }

    private static string Sign(string parameters, string apiSecret)
    {
        var bytes = SHA1.HashData(Encoding.UTF8.GetBytes(parameters + apiSecret));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
