// Copyright (c) Nazar Ivchenko. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace DocumentExtractor.Core.Exceptions;

/// <summary>
/// Exception thrown when extraction operations fail.
/// </summary>
public class ExtractionException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExtractionException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public ExtractionException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ExtractionException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The inner exception.</param>
    public ExtractionException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ExtractionException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="jobId">The job identifier.</param>
    /// <param name="statusCode">The HTTP status code if applicable.</param>
    public ExtractionException(string message, string jobId, int? statusCode = null)
        : base(message)
    {
        this.JobId = jobId;
        this.StatusCode = statusCode;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ExtractionException"/> class.
    /// </summary>
    public ExtractionException()
    {
    }

    /// <summary>
    /// Gets the job identifier related to this error.
    /// </summary>
    public string? JobId { get; }

    /// <summary>
    /// Gets the HTTP status code if this error came from an API response.
    /// </summary>
    public int? StatusCode { get; }
}
