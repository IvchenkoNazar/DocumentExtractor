// Copyright (c) Nazar Ivchenko. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System.Text.Json;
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
/// Unit tests for <see cref="SchemaGenerationService"/> argument validation and polling logic.
/// </summary>
public class SchemaGenerationServiceTests
{
    private readonly Mock<IApiClient> mockApiClient;
    private readonly Mock<IExtractionService> mockExtractionService;
    private readonly Mock<ILogger<SchemaGenerationService>> mockLogger;
    private readonly SchemaGenerationService service;

    /// <summary>
    /// Initializes a new instance of the <see cref="SchemaGenerationServiceTests"/> class.
    /// </summary>
    public SchemaGenerationServiceTests()
    {
        this.mockApiClient = new Mock<IApiClient>();
        this.mockExtractionService = new Mock<IExtractionService>();
        this.mockLogger = new Mock<ILogger<SchemaGenerationService>>();
        this.service = new SchemaGenerationService(
            this.mockApiClient.Object,
            this.mockExtractionService.Object,
            this.mockLogger.Object);
    }

    [Fact]
    public async Task SubmitSchemaGenerationJobAsync_WithNullFilePath_ThrowsArgumentException()
    {
        // Arrange
        var webhookUrl = new Uri("https://webhook.example.com");

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            this.service.SubmitSchemaGenerationJobAsync(null!, webhookUrl));
    }

    [Fact]
    public async Task SubmitSchemaGenerationJobAsync_WithNullWebhookUrl_ThrowsArgumentNullException()
    {
        // Arrange
        var filePath = "/path/to/sample.pdf";

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() =>
            this.service.SubmitSchemaGenerationJobAsync(filePath, null!));
    }

    [Fact]
    public async Task WaitForSchemaAsync_WhenJobCompletes_ReturnsSchema()
    {
        // Arrange
        var jobId = "job-123";
        var expectedSchema = new ExtractionSchema
        {
            Type = "object",
            Properties = new Dictionary<string, SchemaProperty>
            {
                ["name"] = new SchemaProperty { Type = "string" },
            },
        };

        var completedJob = new ExtractionJob
        {
            JobId = jobId,
            Status = ExtractionJobStatus.Completed,
            Result = JsonDocument.Parse(JsonSerializer.Serialize(expectedSchema)).RootElement,
        };

        this.mockExtractionService
            .Setup(x => x.GetJobStatusAsync(jobId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(completedJob);

        // Act
        var schema = await this.service.WaitForSchemaAsync(jobId, TimeSpan.FromSeconds(10));

        // Assert
        schema.Should().NotBeNull();
        schema!.Type.Should().Be("object");
        schema.Properties.Should().ContainKey("name");
    }

    [Fact]
    public async Task WaitForSchemaAsync_WhenJobNotFound_ReturnsNull()
    {
        // Arrange
        var jobId = "job-404";

        this.mockExtractionService
            .Setup(x => x.GetJobStatusAsync(jobId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ExtractionJob?)null);

        // Act
        var schema = await this.service.WaitForSchemaAsync(jobId, TimeSpan.FromSeconds(5));

        // Assert
        schema.Should().BeNull();
    }

    [Fact]
    public async Task WaitForSchemaAsync_WhenJobFails_ThrowsExtractionException()
    {
        // Arrange
        var jobId = "job-failed";
        var failedJob = new ExtractionJob
        {
            JobId = jobId,
            Status = ExtractionJobStatus.Failed,
            Error = "Processing failed",
        };

        this.mockExtractionService
            .Setup(x => x.GetJobStatusAsync(jobId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(failedJob);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ExtractionException>(() =>
            this.service.WaitForSchemaAsync(jobId, TimeSpan.FromSeconds(5)));

        exception.Message.Should().Contain("Processing failed");
    }

    [Fact]
    public async Task WaitForSchemaAsync_WhenJobCancelled_ReturnsNull()
    {
        // Arrange
        var jobId = "job-cancelled";
        var cancelledJob = new ExtractionJob
        {
            JobId = jobId,
            Status = ExtractionJobStatus.Cancelled,
        };

        this.mockExtractionService
            .Setup(x => x.GetJobStatusAsync(jobId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cancelledJob);

        // Act
        var schema = await this.service.WaitForSchemaAsync(jobId, TimeSpan.FromSeconds(5));

        // Assert
        schema.Should().BeNull();
    }

    [Fact]
    public async Task WaitForSchemaAsync_WhenTimeout_ReturnsNull()
    {
        // Arrange
        var jobId = "job-timeout";
        var pendingJob = new ExtractionJob
        {
            JobId = jobId,
            Status = ExtractionJobStatus.Pending,
        };

        this.mockExtractionService
            .Setup(x => x.GetJobStatusAsync(jobId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pendingJob);

        // Act
        var schema = await this.service.WaitForSchemaAsync(jobId, TimeSpan.FromMilliseconds(100));

        // Assert
        schema.Should().BeNull();
    }

    [Fact]
    public async Task WaitForSchemaAsync_WhenCompletedButNoResult_ThrowsExtractionException()
    {
        // Arrange
        var jobId = "job-no-result";
        var completedJob = new ExtractionJob
        {
            JobId = jobId,
            Status = ExtractionJobStatus.Completed,
            Result = null,
        };

        this.mockExtractionService
            .Setup(x => x.GetJobStatusAsync(jobId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(completedJob);

        // Act & Assert
        await Assert.ThrowsAsync<ExtractionException>(() =>
            this.service.WaitForSchemaAsync(jobId, TimeSpan.FromSeconds(5)));
    }

    [Fact]
    public async Task WaitForSchemaAsync_WithNullJobId_ThrowsArgumentException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            this.service.WaitForSchemaAsync(null!));
    }

    [Fact]
    public async Task WaitForSchemaAsync_PollsMultipleTimes_UntilCompletion()
    {
        // Arrange
        var jobId = "job-polling";
        var pendingJob = new ExtractionJob
        {
            JobId = jobId,
            Status = ExtractionJobStatus.Pending,
        };
        var inProgressJob = new ExtractionJob
        {
            JobId = jobId,
            Status = ExtractionJobStatus.InProgress,
        };
        var completedJob = new ExtractionJob
        {
            JobId = jobId,
            Status = ExtractionJobStatus.Completed,
            Result = JsonDocument.Parse("{\"type\":\"object\"}").RootElement,
        };

        var callCount = 0;
        this.mockExtractionService
            .Setup(x => x.GetJobStatusAsync(jobId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(() =>
            {
                callCount++;
                return callCount switch
                {
                    1 => pendingJob,
                    2 => inProgressJob,
                    _ => completedJob,
                };
            });

        // Act
        var schema = await this.service.WaitForSchemaAsync(jobId, TimeSpan.FromSeconds(30));

        // Assert
        schema.Should().NotBeNull();
        callCount.Should().BeGreaterThan(2);
    }

    [Fact]
    public void Constructor_WithNullApiClient_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            new SchemaGenerationService(null!, this.mockExtractionService.Object, this.mockLogger.Object));
    }

    [Fact]
    public void Constructor_WithNullExtractionService_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            new SchemaGenerationService(this.mockApiClient.Object, null!, this.mockLogger.Object));
    }

    [Fact]
    public void Constructor_WithNullLogger_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            new SchemaGenerationService(this.mockApiClient.Object, this.mockExtractionService.Object, null!));
    }
}
