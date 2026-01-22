// Copyright (c) Nazar Ivchenko. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace DocumentExtractor.Core.Interfaces;

/// <summary>
/// HTTP client for interacting with the extraction API.
/// </summary>
public interface IApiClient
{
    /// <summary>
    /// Submits a file-based request to the API.
    /// </summary>
    /// <typeparam name="TResponse">The expected response type.</typeparam>
    /// <param name="endpoint">The API endpoint path.</param>
    /// <param name="filePath">Path to the file to upload.</param>
    /// <param name="formData">Additional form data fields.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The API response.</returns>
    Task<TResponse> PostFileAsync<TResponse>(
        string endpoint,
        string filePath,
        Dictionary<string, string> formData,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets data from the API.
    /// </summary>
    /// <typeparam name="TResponse">The expected response type.</typeparam>
    /// <param name="endpoint">The API endpoint path.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The API response.</returns>
    Task<TResponse> GetAsync<TResponse>(
        string endpoint,
        CancellationToken cancellationToken = default);
}
