// Copyright (c) Nazar Ivchenko. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System.Text.Json;
using DocumentExtractor.Core.Exceptions;
using DocumentExtractor.Core.Interfaces;
using DocumentExtractor.Core.Models;
using Microsoft.Extensions.Logging;

namespace DocumentExtractor.Infrastructure.Services;

/// <summary>
/// Service for extracting structured data from documents.
/// </summary>
public class ExtractionService : IExtractionService
{
    private readonly IApiClient apiClient;
    private readonly ILogger<ExtractionService> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExtractionService"/> class.
    /// </summary>
    /// <param name="apiClient">The API client.</param>
    /// <param name="logger">The logger.</param>
    public ExtractionService(IApiClient apiClient, ILogger<ExtractionService> logger)
    {
        this.apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc/>
    public async Task<string> SubmitExtractionJobAsync(
        string filePath,
        ExtractionSchema schema,
        Uri webhookUrl,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("File path cannot be null or empty", nameof(filePath));
        }

        if (schema == null)
        {
            throw new ArgumentNullException(nameof(schema));
        }

        if (webhookUrl == null)
        {
            throw new ArgumentNullException(nameof(webhookUrl));
        }

        this.logger.LogInformation("Submitting extraction job for file: {FilePath}", filePath);

        var formData = new Dictionary<string, string>
        {
            ["webhookUrl"] = webhookUrl.ToString(),
            ["schema"] = JsonSerializer.Serialize(schema),
        };

        var response = await this.apiClient.PostFileAsync<SubmitJobResponse>(
            string.Empty,
            filePath,
            formData,
            cancellationToken);

        this.logger.LogInformation("Extraction job submitted: {JobId}", response.JobId);

        return response.JobId;
    }

    /// <inheritdoc/>
    public async Task<ExtractionJob?> GetJobStatusAsync(
        string jobId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(jobId))
        {
            throw new ArgumentException("Job ID cannot be null or empty", nameof(jobId));
        }

        this.logger.LogDebug("Getting status for job: {JobId}", jobId);

        try
        {
            var job = await this.apiClient.GetAsync<ExtractionJob>(
                $"/{jobId}",
                cancellationToken);

            return job;
        }
        catch (ExtractionException ex) when (ex.StatusCode == 404)
        {
            this.logger.LogWarning("Job not found: {JobId}", jobId);
            return null;
        }
    }

    /// <inheritdoc/>
    public async Task<List<ExtractionJob>> GetJobHistoryAsync(
        int limit = 20,
        int offset = 0,
        CancellationToken cancellationToken = default)
    {
        if (limit <= 0)
        {
            throw new ArgumentException("Limit must be greater than 0", nameof(limit));
        }

        if (offset < 0)
        {
            throw new ArgumentException("Offset cannot be negative", nameof(offset));
        }

        this.logger.LogDebug("Getting job history: limit={Limit}, offset={Offset}", limit, offset);

        var response = await this.apiClient.GetAsync<JobHistoryResponse>(
            $"?limit={limit}&offset={offset}",
            cancellationToken);

        return response.Data;
    }

    private class SubmitJobResponse
    {
        public string JobId { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;
    }

    private class JobHistoryResponse
    {
        public List<ExtractionJob> Data { get; set; } = new();
    }
}
