// Copyright (c) Nazar Ivchenko. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;

namespace DocumentExtractor.Core.Interfaces;

/// <summary>
/// Service for generating extraction schemas from sample documents.
/// </summary>
public interface ISchemaGenerationService
{
    /// <summary>
    /// Submits a schema generation job.
    /// </summary>
    /// <param name="filePath">Path to the sample document.</param>
    /// <param name="webhookUrl">URL to receive webhook notifications.</param>
    /// <param name="extractedExample">Optional example of desired extracted data.</param>
    /// <param name="hints">Optional hints for schema generation.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The job identifier.</returns>
    Task<string> SubmitSchemaGenerationJobAsync(
        string filePath,
        Uri webhookUrl,
        Dictionary<string, object>? extractedExample = null,
        SchemaGenerationHints? hints = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Waits for a schema generation job to complete and returns the schema.
    /// </summary>
    /// <param name="jobId">The job identifier.</param>
    /// <param name="timeout">Maximum time to wait. Defaults to 2 minutes.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The generated schema, or null if timeout or failure.</returns>
    Task<Models.ExtractionSchema?> WaitForSchemaAsync(
        string jobId,
        TimeSpan? timeout = null,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Provides hints to guide schema generation.
/// </summary>
public class SchemaGenerationHints
{
    /// <summary>
    /// Gets the list of required field names.
    /// </summary>
    public Collection<string>? RequiredFields { get; }

    /// <summary>
    /// Gets preferred types for specific fields.
    /// </summary>
    public Dictionary<string, string>? PreferredTypes { get; }

    /// <summary>
    /// Gets or sets a value indicating whether to include field descriptions.
    /// </summary>
    public bool IncludeDescriptions { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether to include example data.
    /// </summary>
    public bool IncludeExamples { get; set; } = true;
}
