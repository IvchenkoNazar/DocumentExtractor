// Copyright (c) Nazar Ivchenko. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace DocumentExtractor.Infrastructure.Configuration;

/// <summary>
/// Configuration settings for the extraction API.
/// </summary>
public class ExtractionApiSettings
{
    /// <summary>
    /// Gets or sets the base URL of the extraction API.
    /// </summary>
    public string BaseUrl { get; set; } = "http://localhost:3000/api/v1/extraction";

    /// <summary>
    /// Gets or sets the API key for authentication.
    /// </summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the request timeout in seconds.
    /// </summary>
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// Gets or sets the webhook URL for receiving async notifications.
    /// </summary>
    public string WebhookUrl { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the maximum number of retry attempts.
    /// </summary>
    public int MaxRetryAttempts { get; set; } = 3;

    /// <summary>
    /// Gets or sets the retry delay in milliseconds.
    /// </summary>
    public int RetryDelayMs { get; set; } = 1000;
}
