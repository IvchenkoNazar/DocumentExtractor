// Copyright (c) Nazar Ivchenko. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System.Text.Json;
using DocumentExtractor.Api.DTOs;
using DocumentExtractor.Core.Interfaces;
using DocumentExtractor.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace DocumentExtractor.Api.Controllers;

/// <summary>
/// Controller for data extraction operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
internal class ExtractionController : ControllerBase
{
    private readonly IExtractionService extractionService;
    private readonly ILogger<ExtractionController> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExtractionController"/> class.
    /// </summary>
    /// <param name="extractionService">Extraction service.</param>
    /// <param name="logger">Logger instance.</param>
    public ExtractionController(
        IExtractionService extractionService,
        ILogger<ExtractionController> logger)
    {
        this.extractionService = extractionService ?? throw new ArgumentNullException(nameof(extractionService));
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Submits a data extraction job.
    /// </summary>
    /// <param name="request">Extraction request.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Job submission response.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(JobSubmissionResponse), StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SubmitExtractionJob(
        [FromBody] ExtractDataRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var schemaJson = JsonSerializer.Serialize(request.Schema);
            var schema = JsonSerializer.Deserialize<ExtractionSchema>(schemaJson);

            if (schema == null)
            {
                return this.BadRequest(new ErrorResponse { Message = "Invalid schema" });
            }

            var jobId = await this.extractionService.SubmitExtractionJobAsync(
                request.FilePath,
                schema,
                new Uri(request.WebhookUrl),
                cancellationToken);

            return this.Accepted(new JobSubmissionResponse
            {
                JobId = jobId,
                Message = "Extraction job submitted successfully",
            });
        }
        catch (Exception ex)
        {
            this.logger.LogError(ex, "Error submitting extraction job");
            return this.StatusCode(500, new ErrorResponse
            {
                Message = "An error occurred while submitting the extraction job",
                Details = ex.Message,
            });
        }
    }

    /// <summary>
    /// Gets the status of an extraction job.
    /// </summary>
    /// <param name="jobId">Job ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Job status response.</returns>
    [HttpGet("{jobId}")]
    [ProducesResponseType(typeof(JobStatusResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetJobStatus(
        string jobId,
        CancellationToken cancellationToken)
    {
        try
        {
            var job = await this.extractionService.GetJobStatusAsync(jobId, cancellationToken);

            if (job == null)
            {
                return this.NotFound(new ErrorResponse
                {
                    Message = $"Job with ID '{jobId}' not found",
                });
            }

            return this.Ok(new JobStatusResponse
            {
                JobId = job.JobId,
                Status = job.Status.ToString(),
                Type = job.JobType.ToString(),
                CreatedAt = job.Timestamps.Created,
                CompletedAt = job.Timestamps.Completed,
                TokensUsed = job.Usage?.Tokens,
                Result = job.Result?.GetRawText() is { } rawText ? JsonSerializer.Deserialize<Dictionary<string, object>>(rawText) : null,
                Error = job.Error,
            });
        }
        catch (Exception ex)
        {
            this.logger.LogError(ex, "Error getting job status for job {JobId}", jobId);
            return this.NotFound(new ErrorResponse
            {
                Message = $"Job with ID '{jobId}' not found",
                Details = ex.Message,
            });
        }
    }

    /// <summary>
    /// Gets the history of extraction jobs.
    /// </summary>
    /// <param name="page">Page number.</param>
    /// <param name="pageSize">Page size.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of jobs.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<JobStatusResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetJobHistory(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var jobs = await this.extractionService.GetJobHistoryAsync(page, pageSize, cancellationToken);

            var response = jobs.Select(j => new JobStatusResponse
            {
                JobId = j.JobId,
                Status = j.Status.ToString(),
                Type = j.JobType.ToString(),
                CreatedAt = j.Timestamps.Created,
                CompletedAt = j.Timestamps.Completed,
                TokensUsed = j.Usage?.Tokens,
                Result = j.Result?.GetRawText() is { } rawText ? JsonSerializer.Deserialize<Dictionary<string, object>>(rawText) : null,
                Error = j.Error,
            });

            return this.Ok(response);
        }
        catch (Exception ex)
        {
            this.logger.LogError(ex, "Error getting job history");
            return this.StatusCode(500, new ErrorResponse
            {
                Message = "An error occurred while retrieving job history",
                Details = ex.Message,
            });
        }
    }
}
