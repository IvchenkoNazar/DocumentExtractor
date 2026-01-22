// Copyright (c) Nazar Ivchenko. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace DocumentExtractor.Core.Interfaces;

/// <summary>
/// Service for extracting structured data from documents.
/// </summary>
public interface IExtractionService
{
    /// <summary>
    /// Submits an extraction job to process a document.
    /// </summary>
    /// <param name="filePath">Path to the document file.</param>
    /// <param name="schema">The extraction schema.</param>
    /// <param name="webhookUrl">URL to receive webhook notifications.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The job identifier.</returns>
    Task<string> SubmitExtractionJobAsync(
        string filePath,
        Models.ExtractionSchema schema,
        Uri webhookUrl,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the status and result of an extraction job.
    /// </summary>
    /// <param name="jobId">The job identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The job details, or null if not found.</returns>
    Task<Models.ExtractionJob?> GetJobStatusAsync(
        string jobId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the history of extraction jobs.
    /// </summary>
    /// <param name="limit">Maximum number of jobs to return.</param>
    /// <param name="offset">Number of jobs to skip.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of extraction jobs.</returns>
    Task<List<Models.ExtractionJob>> GetJobHistoryAsync(
        int limit = 20,
        int offset = 0,
        CancellationToken cancellationToken = default);
}
