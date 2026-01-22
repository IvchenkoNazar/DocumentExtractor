// Copyright (c) Nazar Ivchenko. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using DocumentExtractor.Api.DTOs;
using DocumentExtractor.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DocumentExtractor.Api.Controllers;

/// <summary>
/// Controller for schema generation operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
internal class SchemaController : ControllerBase
{
    private readonly ISchemaGenerationService schemaService;
    private readonly ILogger<SchemaController> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="SchemaController"/> class.
    /// </summary>
    /// <param name="schemaService">Schema generation service.</param>
    /// <param name="logger">Logger instance.</param>
    public SchemaController(
        ISchemaGenerationService schemaService,
        ILogger<SchemaController> logger)
    {
        this.schemaService = schemaService ?? throw new ArgumentNullException(nameof(schemaService));
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Submits a schema generation job.
    /// </summary>
    /// <param name="request">Schema generation request.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Job submission response.</returns>
    [HttpPost("generate")]
    [ProducesResponseType(typeof(JobSubmissionResponse), StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GenerateSchema(
        [FromBody] GenerateSchemaRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var jobId = await this.schemaService.SubmitSchemaGenerationJobAsync(
                request.FilePath,
                new Uri(request.WebhookUrl),
                cancellationToken: cancellationToken);

            return this.Accepted(new JobSubmissionResponse
            {
                JobId = jobId,
                Message = "Schema generation job submitted successfully",
            });
        }
        catch (Exception ex)
        {
            this.logger.LogError(ex, "Error submitting schema generation job");
            return this.StatusCode(500, new ErrorResponse
            {
                Message = "An error occurred while submitting the schema generation job",
                Details = ex.Message,
            });
        }
    }

    /// <summary>
    /// Gets the generated schema for a job.
    /// </summary>
    /// <param name="jobId">Job ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Generated schema.</returns>
    [HttpGet("{jobId}")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSchema(
        string jobId,
        CancellationToken cancellationToken)
    {
        try
        {
            var schema = await this.schemaService.WaitForSchemaAsync(
                jobId,
                timeout: TimeSpan.FromSeconds(30),
                cancellationToken: cancellationToken);

            return this.Ok(schema);
        }
        catch (TimeoutException)
        {
            return this.Accepted(new
            {
                Message = "Schema generation is still in progress",
                JobId = jobId,
            });
        }
        catch (Exception ex)
        {
            this.logger.LogError(ex, "Error getting schema for job {JobId}", jobId);
            return this.NotFound(new ErrorResponse
            {
                Message = $"Schema for job '{jobId}' not found",
                Details = ex.Message,
            });
        }
    }
}
