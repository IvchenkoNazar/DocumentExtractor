// Copyright (c) Nazar Ivchenko. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System.Text.Json;
using DocumentExtractor.Core.Models;
using FluentAssertions;
using Xunit;

namespace DocumentExtractor.Core.Tests.Models;

/// <summary>
/// Unit tests for <see cref="ExtractionJob"/> serialization and behavior.
/// </summary>
public class ExtractionJobTests
{
    [Fact]
    public void SerializeExtractionJob_WithAllProperties_ProducesCorrectJson()
    {
        // Arrange
        var job = new ExtractionJob
        {
            JobId = "job-123",
            JobType = ExtractionJobType.Extraction,
            Status = ExtractionJobStatus.Completed,
            Result = JsonDocument.Parse("{\"name\":\"John\"}").RootElement,
            Error = null,
            Usage = new TokenUsage
            {
                Tokens = 150,
                PromptTokens = 100,
                CompletionTokens = 50,
                EstimatedCost = 0.0025,
                ProcessingTimeMs = 1500,
            },
            Timestamps = new JobTimestamps
            {
                Created = new DateTime(2024, 1, 1, 10, 0, 0, DateTimeKind.Utc),
                Started = new DateTime(2024, 1, 1, 10, 0, 5, DateTimeKind.Utc),
                Completed = new DateTime(2024, 1, 1, 10, 0, 10, DateTimeKind.Utc),
            },
            RetryCount = 0,
        };

        // Act
        var json = JsonSerializer.Serialize(job);
        var deserialized = JsonSerializer.Deserialize<ExtractionJob>(json);

        // Assert
        deserialized.Should().NotBeNull();
        deserialized!.JobId.Should().Be("job-123");
        deserialized.JobType.Should().Be(ExtractionJobType.Extraction);
        deserialized.Status.Should().Be(ExtractionJobStatus.Completed);
        deserialized.Result.Should().NotBeNull();
        deserialized.Usage.Should().NotBeNull();
        deserialized.Usage!.Tokens.Should().Be(150);
        deserialized.Usage.PromptTokens.Should().Be(100);
        deserialized.Usage.CompletionTokens.Should().Be(50);
        deserialized.Usage.EstimatedCost.Should().Be(0.0025);
        deserialized.Usage.ProcessingTimeMs.Should().Be(1500);
        deserialized.Timestamps.Created.Should().Be(new DateTime(2024, 1, 1, 10, 0, 0, DateTimeKind.Utc));
        deserialized.RetryCount.Should().Be(0);
    }

    [Fact]
    public void SerializeExtractionJob_WithMinimalProperties_ProducesCorrectJson()
    {
        // Arrange
        var job = new ExtractionJob
        {
            JobId = "job-456",
            JobType = ExtractionJobType.SchemaGeneration,
            Status = ExtractionJobStatus.Pending,
        };

        // Act
        var json = JsonSerializer.Serialize(job);
        var deserialized = JsonSerializer.Deserialize<ExtractionJob>(json);

        // Assert
        deserialized.Should().NotBeNull();
        deserialized!.JobId.Should().Be("job-456");
        deserialized.JobType.Should().Be(ExtractionJobType.SchemaGeneration);
        deserialized.Status.Should().Be(ExtractionJobStatus.Pending);
        deserialized.Result.Should().BeNull();
        deserialized.Error.Should().BeNull();
        deserialized.Usage.Should().BeNull();
    }

    [Theory]
    [InlineData(ExtractionJobStatus.Pending, "Pending")]
    [InlineData(ExtractionJobStatus.InProgress, "InProgress")]
    [InlineData(ExtractionJobStatus.Completed, "Completed")]
    [InlineData(ExtractionJobStatus.Failed, "Failed")]
    [InlineData(ExtractionJobStatus.Cancelled, "Cancelled")]
    public void SerializeExtractionJobStatus_EnumValue_SerializesAsString(ExtractionJobStatus status, string expectedString)
    {
        // Arrange
        var job = new ExtractionJob
        {
            JobId = "test",
            Status = status,
        };

        // Act
        var json = JsonSerializer.Serialize(job);

        // Assert
        json.Should().Contain($"\"status\":\"{expectedString}\"");
    }

    [Theory]
    [InlineData(ExtractionJobType.Extraction, "Extraction")]
    [InlineData(ExtractionJobType.SchemaGeneration, "SchemaGeneration")]
    public void SerializeExtractionJobType_EnumValue_SerializesAsString(ExtractionJobType type, string expectedString)
    {
        // Arrange
        var job = new ExtractionJob
        {
            JobId = "test",
            JobType = type,
        };

        // Act
        var json = JsonSerializer.Serialize(job);

        // Assert
        json.Should().Contain($"\"jobType\":\"{expectedString}\"");
    }

    [Fact]
    public void DeserializeExtractionJob_WithEnumStrings_ParsesCorrectly()
    {
        // Arrange
        var json = """
        {
            "jobId": "job-789",
            "jobType": "Extraction",
            "status": "Completed",
            "retryCount": 0
        }
        """;

        // Act
        var job = JsonSerializer.Deserialize<ExtractionJob>(json);

        // Assert
        job.Should().NotBeNull();
        job!.JobId.Should().Be("job-789");
        job.JobType.Should().Be(ExtractionJobType.Extraction);
        job.Status.Should().Be(ExtractionJobStatus.Completed);
    }

    [Fact]
    public void SerializeTokenUsage_WithAllProperties_ProducesCorrectJson()
    {
        // Arrange
        var usage = new TokenUsage
        {
            Tokens = 200,
            PromptTokens = 150,
            CompletionTokens = 50,
            EstimatedCost = 0.005,
            ProcessingTimeMs = 2000,
        };

        // Act
        var json = JsonSerializer.Serialize(usage);
        var deserialized = JsonSerializer.Deserialize<TokenUsage>(json);

        // Assert
        deserialized.Should().NotBeNull();
        deserialized!.Tokens.Should().Be(200);
        deserialized.PromptTokens.Should().Be(150);
        deserialized.CompletionTokens.Should().Be(50);
        deserialized.EstimatedCost.Should().Be(0.005);
        deserialized.ProcessingTimeMs.Should().Be(2000);
    }

    [Fact]
    public void SerializeJobTimestamps_WithAllProperties_ProducesCorrectJson()
    {
        // Arrange
        var timestamps = new JobTimestamps
        {
            Created = new DateTime(2024, 1, 1, 10, 0, 0, DateTimeKind.Utc),
            Started = new DateTime(2024, 1, 1, 10, 0, 5, DateTimeKind.Utc),
            Completed = new DateTime(2024, 1, 1, 10, 0, 10, DateTimeKind.Utc),
        };

        // Act
        var json = JsonSerializer.Serialize(timestamps);
        var deserialized = JsonSerializer.Deserialize<JobTimestamps>(json);

        // Assert
        deserialized.Should().NotBeNull();
        deserialized!.Created.Should().Be(new DateTime(2024, 1, 1, 10, 0, 0, DateTimeKind.Utc));
        deserialized.Started.Should().Be(new DateTime(2024, 1, 1, 10, 0, 5, DateTimeKind.Utc));
        deserialized.Completed.Should().Be(new DateTime(2024, 1, 1, 10, 0, 10, DateTimeKind.Utc));
    }

    [Fact]
    public void SerializeJobTimestamps_WithNullableProperties_HandlesNullCorrectly()
    {
        // Arrange
        var timestamps = new JobTimestamps
        {
            Created = new DateTime(2024, 1, 1, 10, 0, 0, DateTimeKind.Utc),
            Started = null,
            Completed = null,
        };

        // Act
        var json = JsonSerializer.Serialize(timestamps);
        var deserialized = JsonSerializer.Deserialize<JobTimestamps>(json);

        // Assert
        deserialized.Should().NotBeNull();
        deserialized!.Created.Should().Be(new DateTime(2024, 1, 1, 10, 0, 0, DateTimeKind.Utc));
        deserialized.Started.Should().BeNull();
        deserialized.Completed.Should().BeNull();
    }

    [Fact]
    public void ExtractionJob_WithFailedStatus_IncludesErrorMessage()
    {
        // Arrange
        var job = new ExtractionJob
        {
            JobId = "job-error",
            JobType = ExtractionJobType.Extraction,
            Status = ExtractionJobStatus.Failed,
            Error = "File processing failed: Invalid format",
        };

        // Act
        var json = JsonSerializer.Serialize(job);
        var deserialized = JsonSerializer.Deserialize<ExtractionJob>(json);

        // Assert
        deserialized.Should().NotBeNull();
        deserialized!.Status.Should().Be(ExtractionJobStatus.Failed);
        deserialized.Error.Should().Be("File processing failed: Invalid format");
    }
}
