// Copyright (c) Nazar Ivchenko. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System.ComponentModel.DataAnnotations;

namespace DocumentExtractor.Api.DTOs;

/// <summary>
/// Request DTO for schema generation.
/// </summary>
internal class GenerateSchemaRequest
{
    /// <summary>
    /// Gets or sets the file path or content to generate schema from.
    /// </summary>
    [Required]
    public string FilePath { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the optional webhook URL for notifications.
    /// </summary>
    public string? WebhookUrl { get; set; }
}

/// <summary>
/// Request DTO for data extraction.
/// </summary>
internal class ExtractDataRequest
{
    /// <summary>
    /// Gets or sets the file path to extract data from.
    /// </summary>
    [Required]
    public string FilePath { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the extraction schema.
    /// </summary>
    [Required]
    public object Schema { get; set; } = new();

    /// <summary>
    /// Gets or sets the optional webhook URL.
    /// </summary>
    public string? WebhookUrl { get; set; }
}

/// <summary>
/// Response DTO for job submission.
/// </summary>
internal class JobSubmissionResponse
{
    /// <summary>
    /// Gets or sets the job ID.
    /// </summary>
    public string JobId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the message.
    /// </summary>
    public string Message { get; set; } = string.Empty;
}

/// <summary>
/// Response DTO for job status.
/// </summary>
internal class JobStatusResponse
{
    /// <summary>
    /// Gets or sets the job ID.
    /// </summary>
    public string JobId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the job status.
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the job type.
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the created timestamp.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the completed timestamp.
    /// </summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// Gets or sets the number of tokens used.
    /// </summary>
    public int? TokensUsed { get; set; }

    /// <summary>
    /// Gets or sets the extraction result.
    /// </summary>
    public Dictionary<string, object>? Result { get; set; }

    /// <summary>
    /// Gets or sets the error message if failed.
    /// </summary>
    public string? Error { get; set; }
}

/// <summary>
/// Response DTO for error responses.
/// </summary>
internal class ErrorResponse
{
    /// <summary>
    /// Gets or sets the error message.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the error details.
    /// </summary>
    public string? Details { get; set; }

    /// <summary>
    /// Gets or sets the timestamp.
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
