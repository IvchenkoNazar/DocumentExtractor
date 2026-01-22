// Copyright (c) Nazar Ivchenko. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System.Text.Json;
using DocumentExtractor.Core.Exceptions;
using DocumentExtractor.Core.Interfaces;
using DocumentExtractor.Core.Models;
using Microsoft.Extensions.Logging;

namespace DocumentExtractor.Infrastructure.Services;

/// <summary>
/// Service for generating extraction schemas from sample documents.
/// </summary>
public class SchemaGenerationService : ISchemaGenerationService
{
    private readonly IApiClient apiClient;
    private readonly IExtractionService extractionService;
    private readonly ILogger<SchemaGenerationService> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="SchemaGenerationService"/> class.
    /// </summary>
    /// <param name="apiClient">The API client.</param>
    /// <param name="extractionService">The extraction service.</param>
    /// <param name="logger">The logger.</param>
    public SchemaGenerationService(
        IApiClient apiClient,
        IExtractionService extractionService,
        ILogger<SchemaGenerationService> logger)
    {
        this.apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
        this.extractionService = extractionService ?? throw new ArgumentNullException(nameof(extractionService));
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc/>
    public async Task<string> SubmitSchemaGenerationJobAsync(
        string filePath,
        Uri webhookUrl,
        Dictionary<string, object>? extractedExample = null,
        SchemaGenerationHints? hints = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("File path cannot be null or empty", nameof(filePath));
        }

        if (webhookUrl == null)
        {
            throw new ArgumentNullException(nameof(webhookUrl));
        }

        this.logger.LogInformation("Submitting schema generation job for file: {FilePath}", filePath);

        var formData = new Dictionary<string, string>
        {
            ["webhookUrl"] = webhookUrl.ToString(),
        };

        if (extractedExample != null)
        {
            formData["extractedExample"] = JsonSerializer.Serialize(extractedExample);
        }

        if (hints != null)
        {
            formData["hints"] = JsonSerializer.Serialize(new
            {
                requiredFields = hints.RequiredFields,
                preferredTypes = hints.PreferredTypes,
                includeDescriptions = hints.IncludeDescriptions,
                includeExamples = hints.IncludeExamples,
            });
        }

        var response = await this.apiClient.PostFileAsync<SubmitJobResponse>(
            "/schema/generate",
            filePath,
            formData,
            cancellationToken);

        this.logger.LogInformation("Schema generation job submitted: {JobId}", response.JobId);

        return response.JobId;
    }

    /// <inheritdoc/>
    public async Task<ExtractionSchema?> WaitForSchemaAsync(
        string jobId,
        TimeSpan? timeout = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(jobId))
        {
            throw new ArgumentException("Job ID cannot be null or empty", nameof(jobId));
        }

        var actualTimeout = timeout ?? TimeSpan.FromMinutes(2);
        var pollInterval = TimeSpan.FromSeconds(2);
        var endTime = DateTime.UtcNow.Add(actualTimeout);

        this.logger.LogInformation(
            "Waiting for schema generation job {JobId} to complete (timeout: {Timeout})",
            jobId,
            actualTimeout);

        while (DateTime.UtcNow < endTime)
        {
            var job = await this.extractionService.GetJobStatusAsync(jobId, cancellationToken);

            if (job == null)
            {
                this.logger.LogWarning("Job not found: {JobId}", jobId);
                return null;
            }

            this.logger.LogDebug("Job {JobId} status: {Status}", jobId, job.Status);

            if (job.Status == ExtractionJobStatus.Completed)
            {
                this.logger.LogInformation("Schema generation completed for job {JobId}", jobId);

                if (job.Result == null)
                {
                    throw new ExtractionException("Job completed but no result available", jobId);
                }

                var schema = JsonSerializer.Deserialize<ExtractionSchema>(
                    job.Result.Value.GetRawText());

                return schema;
            }

            if (job.Status == ExtractionJobStatus.Failed)
            {
                this.logger.LogError("Schema generation failed for job {JobId}: {Error}", jobId, job.Error);
                throw new ExtractionException($"Schema generation failed: {job.Error}", jobId);
            }

            if (job.Status == ExtractionJobStatus.Cancelled)
            {
                this.logger.LogWarning("Schema generation cancelled for job {JobId}", jobId);
                return null;
            }

            await Task.Delay(pollInterval, cancellationToken);
        }

        this.logger.LogWarning("Timeout waiting for schema generation job {JobId}", jobId);
        return null;
    }

    private class SubmitJobResponse
    {
        public string JobId { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;
    }
}
