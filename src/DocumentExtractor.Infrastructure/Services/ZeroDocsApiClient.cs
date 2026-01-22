// Copyright (c) Nazar Ivchenko. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System.Net.Http.Headers;
using System.Text.Json;
using DocumentExtractor.Core.Exceptions;
using DocumentExtractor.Core.Interfaces;
using DocumentExtractor.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DocumentExtractor.Infrastructure.Services;

/// <summary>
/// HTTP client for interacting with the ZeroDocs extraction API.
/// </summary>
public class ZeroDocsApiClient : IApiClient
{
    private readonly HttpClient httpClient;
    private readonly ExtractionApiSettings settings;
    private readonly ILogger<ZeroDocsApiClient> logger;
    private readonly JsonSerializerOptions jsonOptions;

    /// <summary>
    /// Initializes a new instance of the <see cref="ZeroDocsApiClient"/> class.
    /// </summary>
    /// <param name="httpClient">The HTTP client.</param>
    /// <param name="settings">The API settings.</param>
    /// <param name="logger">The logger.</param>
    public ZeroDocsApiClient(
        HttpClient httpClient,
        IOptions<ExtractionApiSettings> settings,
        ILogger<ZeroDocsApiClient> logger)
    {
        this.httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        this.settings = settings?.Value ?? throw new ArgumentNullException(nameof(settings));
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));

        this.jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        };

        this.ConfigureHttpClient();
    }

    /// <inheritdoc/>
    public async Task<TResponse> PostFileAsync<TResponse>(
        string endpoint,
        string filePath,
        Dictionary<string, string> formData,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(endpoint))
        {
            throw new ArgumentException("Endpoint cannot be null or empty", nameof(endpoint));
        }

        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("File path cannot be null or empty", nameof(filePath));
        }

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"File not found: {filePath}", filePath);
        }

        this.logger.LogInformation("Posting file to {Endpoint}: {FilePath}", endpoint, filePath);

        using var content = new MultipartFormDataContent();

        // Add file
        var fileStream = File.OpenRead(filePath);
        var fileContent = new StreamContent(fileStream);
        fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("application/octet-stream");
        content.Add(fileContent, "file", Path.GetFileName(filePath));

        // Add form fields
        foreach (var (key, value) in formData)
        {
            content.Add(new StringContent(value), key);
        }

        try
        {
            var response = await this.httpClient.PostAsync(endpoint, content, cancellationToken);

            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                this.logger.LogError(
                    "API request failed with status {StatusCode}: {Response}",
                    response.StatusCode,
                    responseBody);

                throw new ExtractionException(
                    $"API request failed: {response.StatusCode}",
                    string.Empty,
                    (int)response.StatusCode);
            }

            this.logger.LogInformation("API request successful: {StatusCode}", response.StatusCode);

            var result = JsonSerializer.Deserialize<TResponse>(responseBody, this.jsonOptions);
            if (object.Equals(result, default(TResponse)))
            {
                throw new ExtractionException("Failed to deserialize API response");
            }

            return result;
        }
        catch (HttpRequestException ex)
        {
            this.logger.LogError(ex, "HTTP request failed");
            throw new ExtractionException("HTTP request failed", ex);
        }
        catch (TaskCanceledException ex)
        {
            this.logger.LogError(ex, "Request timed out");
            throw new ExtractionException("Request timed out", ex);
        }
        finally
        {
            await fileStream.DisposeAsync();
        }
    }

    /// <inheritdoc/>
    public async Task<TResponse> GetAsync<TResponse>(
        string endpoint,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(endpoint))
        {
            throw new ArgumentException("Endpoint cannot be null or empty", nameof(endpoint));
        }

        this.logger.LogInformation("Getting data from {Endpoint}", endpoint);

        try
        {
            var response = await this.httpClient.GetAsync(endpoint, cancellationToken);

            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                this.logger.LogError(
                    "API request failed with status {StatusCode}: {Response}",
                    response.StatusCode,
                    responseBody);

                throw new ExtractionException(
                    $"API request failed: {response.StatusCode}",
                    string.Empty,
                    (int)response.StatusCode);
            }

            this.logger.LogDebug("API response: {Response}", responseBody);

            var result = JsonSerializer.Deserialize<TResponse>(responseBody, this.jsonOptions);
            if (object.Equals(result, default(TResponse)))
            {
                throw new ExtractionException("Failed to deserialize API response");
            }

            return result;
        }
        catch (HttpRequestException ex)
        {
            this.logger.LogError(ex, "HTTP request failed");
            throw new ExtractionException("HTTP request failed", ex);
        }
        catch (TaskCanceledException ex)
        {
            this.logger.LogError(ex, "Request timed out");
            throw new ExtractionException("Request timed out", ex);
        }
    }

    private void ConfigureHttpClient()
    {
        this.httpClient.BaseAddress = new Uri(this.settings.BaseUrl);
        this.httpClient.Timeout = TimeSpan.FromSeconds(this.settings.TimeoutSeconds);

        if (!string.IsNullOrWhiteSpace(this.settings.ApiKey))
        {
            this.httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", this.settings.ApiKey);
        }
    }
}
