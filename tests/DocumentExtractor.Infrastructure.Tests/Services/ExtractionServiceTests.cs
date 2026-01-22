// Copyright (c) Nazar Ivchenko. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using DocumentExtractor.Core.Exceptions;
using DocumentExtractor.Core.Interfaces;
using DocumentExtractor.Core.Models;
using DocumentExtractor.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace DocumentExtractor.Infrastructure.Tests.Services;

/// <summary>
/// Unit tests for <see cref="ExtractionService"/> argument validation and error handling.
/// </summary>
public class ExtractionServiceTests
{
    private readonly Mock<IApiClient> mockApiClient;
    private readonly Mock<ILogger<ExtractionService>> mockLogger;
    private readonly ExtractionService service;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExtractionServiceTests"/> class.
    /// </summary>
    public ExtractionServiceTests()
    {
        this.mockApiClient = new Mock<IApiClient>();
        this.mockLogger = new Mock<ILogger<ExtractionService>>();
        this.service = new ExtractionService(this.mockApiClient.Object, this.mockLogger.Object);
    }

    [Fact]
    public async Task SubmitExtractionJobAsync_WithNullFilePath_ThrowsArgumentException()
    {
        // Arrange
        var schema = new ExtractionSchema();
        var webhookUrl = new Uri("https://webhook.example.com");

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            this.service.SubmitExtractionJobAsync(null!, schema, webhookUrl));
    }

    [Fact]
    public async Task SubmitExtractionJobAsync_WithEmptyFilePath_ThrowsArgumentException()
    {
        // Arrange
        var schema = new ExtractionSchema();
        var webhookUrl = new Uri("https://webhook.example.com");

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            this.service.SubmitExtractionJobAsync(string.Empty, schema, webhookUrl));
    }

    [Fact]
    public async Task SubmitExtractionJobAsync_WithNullSchema_ThrowsArgumentNullException()
    {
        // Arrange
        var filePath = "/path/to/file.pdf";
        var webhookUrl = new Uri("https://webhook.example.com");

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() =>
            this.service.SubmitExtractionJobAsync(filePath, null!, webhookUrl));
    }

    [Fact]
    public async Task SubmitExtractionJobAsync_WithNullWebhookUrl_ThrowsArgumentNullException()
    {
        // Arrange
        var filePath = "/path/to/file.pdf";
        var schema = new ExtractionSchema();

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() =>
            this.service.SubmitExtractionJobAsync(filePath, schema, null!));
    }

    [Fact]
    public async Task GetJobStatusAsync_WithValidJobId_CallsApiClient()
    {
        // Arrange
        var jobId = "job-123";
        var expectedJob = new ExtractionJob
        {
            JobId = jobId,
            Status = ExtractionJobStatus.Completed,
            JobType = ExtractionJobType.Extraction,
        };

        this.mockApiClient
            .Setup(x => x.GetAsync<ExtractionJob>($"/{jobId}", It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedJob);

        // Act
        var job = await this.service.GetJobStatusAsync(jobId);

        // Assert
        job.Should().NotBeNull();
        job!.JobId.Should().Be(jobId);
        job.Status.Should().Be(ExtractionJobStatus.Completed);
    }

    [Fact]
    public async Task GetJobStatusAsync_WhenJobNotFound_ReturnsNull()
    {
        // Arrange
        var jobId = "job-404";

        this.mockApiClient
            .Setup(x => x.GetAsync<ExtractionJob>($"/{jobId}", It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ExtractionException("Not found", jobId, 404));

        // Act
        var job = await this.service.GetJobStatusAsync(jobId);

        // Assert
        job.Should().BeNull();
    }

    [Fact]
    public async Task GetJobStatusAsync_WithNullJobId_ThrowsArgumentException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            this.service.GetJobStatusAsync(null!));
    }

    [Fact]
    public async Task GetJobStatusAsync_WithEmptyJobId_ThrowsArgumentException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            this.service.GetJobStatusAsync(string.Empty));
    }

    [Fact]
    public async Task GetJobStatusAsync_WithNon404Error_ThrowsException()
    {
        // Arrange
        var jobId = "job-500";

        this.mockApiClient
            .Setup(x => x.GetAsync<ExtractionJob>($"/{jobId}", It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ExtractionException("Server error", jobId, 500));

        // Act & Assert
        await Assert.ThrowsAsync<ExtractionException>(() =>
            this.service.GetJobStatusAsync(jobId));
    }

    [Fact]
    public async Task GetJobHistoryAsync_WithZeroLimit_ThrowsArgumentException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            this.service.GetJobHistoryAsync(0, 0));
    }

    [Fact]
    public async Task GetJobHistoryAsync_WithNegativeLimit_ThrowsArgumentException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            this.service.GetJobHistoryAsync(-1, 0));
    }

    [Fact]
    public async Task GetJobHistoryAsync_WithNegativeOffset_ThrowsArgumentException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            this.service.GetJobHistoryAsync(20, -1));
    }

    [Fact]
    public void Constructor_WithNullApiClient_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            new ExtractionService(null!, this.mockLogger.Object));
    }

    [Fact]
    public void Constructor_WithNullLogger_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            new ExtractionService(this.mockApiClient.Object, null!));
    }
}
