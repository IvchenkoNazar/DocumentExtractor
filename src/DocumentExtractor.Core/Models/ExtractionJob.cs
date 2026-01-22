// Copyright (c) Nazar Ivchenko. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System.Text.Json;
using System.Text.Json.Serialization;

namespace DocumentExtractor.Core.Models;

/// <summary>
/// Defines the type of extraction job.
/// </summary>
public enum ExtractionJobType
{
    /// <summary>
    /// Data extraction job.
    /// </summary>
    Extraction,

    /// <summary>
    /// Schema generation job.
    /// </summary>
    SchemaGeneration,
}

/// <summary>
/// Defines the possible statuses of an extraction job.
/// </summary>
public enum ExtractionJobStatus
{
    /// <summary>
    /// Job is waiting to be processed.
    /// </summary>
    Pending,

    /// <summary>
    /// Job is currently being processed.
    /// </summary>
    InProgress,

    /// <summary>
    /// Job completed successfully.
    /// </summary>
    Completed,

    /// <summary>
    /// Job failed with an error.
    /// </summary>
    Failed,

    /// <summary>
    /// Job was cancelled.
    /// </summary>
    Cancelled,
}

/// <summary>
/// Represents an extraction or schema generation job.
/// </summary>
public class ExtractionJob
{
    /// <summary>
    /// Gets or sets the unique job identifier.
    /// </summary>
    [JsonPropertyName("jobId")]
    public string JobId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the type of job (extraction or schema generation).
    /// </summary>
    [JsonPropertyName("jobType")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ExtractionJobType JobType { get; set; }

    /// <summary>
    /// Gets or sets the current status of the job.
    /// </summary>
    [JsonPropertyName("status")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ExtractionJobStatus Status { get; set; }

    /// <summary>
    /// Gets or sets the result data (extracted data or generated schema).
    /// </summary>
    [JsonPropertyName("result")]
    public JsonElement? Result { get; set; }

    /// <summary>
    /// Gets or sets the error message if the job failed.
    /// </summary>
    [JsonPropertyName("error")]
    public string? Error { get; set; }

    /// <summary>
    /// Gets or sets the token usage information.
    /// </summary>
    [JsonPropertyName("usage")]
    public TokenUsage? Usage { get; set; }

    /// <summary>
    /// Gets or sets the job timestamps.
    /// </summary>
    [JsonPropertyName("timestamps")]
    public JobTimestamps Timestamps { get; set; } = new();

    /// <summary>
    /// Gets or sets the number of times the job has been retried.
    /// </summary>
    [JsonPropertyName("retryCount")]
    public int RetryCount { get; set; }
}

/// <summary>
/// Represents token usage and cost information for a job.
/// </summary>
public class TokenUsage
{
    /// <summary>
    /// Gets or sets the total tokens consumed.
    /// </summary>
    [JsonPropertyName("tokens")]
    public int Tokens { get; set; }

    /// <summary>
    /// Gets or sets the prompt tokens.
    /// </summary>
    [JsonPropertyName("promptTokens")]
    public int PromptTokens { get; set; }

    /// <summary>
    /// Gets or sets the completion tokens.
    /// </summary>
    [JsonPropertyName("completionTokens")]
    public int CompletionTokens { get; set; }

    /// <summary>
    /// Gets or sets the estimated cost in USD.
    /// </summary>
    [JsonPropertyName("estimatedCost")]
    public double EstimatedCost { get; set; }

    /// <summary>
    /// Gets or sets the processing time in milliseconds.
    /// </summary>
    [JsonPropertyName("processingTimeMs")]
    public int ProcessingTimeMs { get; set; }
}

/// <summary>
/// Represents timestamps for job lifecycle events.
/// </summary>
public class JobTimestamps
{
    /// <summary>
    /// Gets or sets when the job was created.
    /// </summary>
    [JsonPropertyName("created")]
    public DateTime Created { get; set; }

    /// <summary>
    /// Gets or sets when the job started processing.
    /// </summary>
    [JsonPropertyName("started")]
    public DateTime? Started { get; set; }

    /// <summary>
    /// Gets or sets when the job completed (success or failure).
    /// </summary>
    [JsonPropertyName("completed")]
    public DateTime? Completed { get; set; }
}
