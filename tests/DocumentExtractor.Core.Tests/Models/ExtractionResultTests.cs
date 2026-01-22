// Copyright (c) Nazar Ivchenko. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System.Text.Json;
using DocumentExtractor.Core.Models;
using FluentAssertions;
using Xunit;

namespace DocumentExtractor.Core.Tests.Models;

/// <summary>
/// Unit tests for <see cref="ExtractionResult"/> serialization and behavior.
/// </summary>
public class ExtractionResultTests
{
    [Fact]
    public void SerializeExtractionResult_WithAllProperties_ProducesCorrectJson()
    {
        // Arrange
        var result = new ExtractionResult
        {
            JobId = "job-123",
            Status = ExtractionJobStatus.Completed,
            Message = "Extraction completed successfully",
            Data = new { name = "John Doe", age = 30 },
            Error = null,
            Usage = new TokenUsage
            {
                Tokens = 100,
                PromptTokens = 70,
                CompletionTokens = 30,
                EstimatedCost = 0.002,
                ProcessingTimeMs = 1000,
            },
            Timestamp = new DateTime(2024, 1, 1, 12, 0, 0, DateTimeKind.Utc),
        };

        // Act
        var json = JsonSerializer.Serialize(result);
        var deserialized = JsonSerializer.Deserialize<ExtractionResult>(json);

        // Assert
        deserialized.Should().NotBeNull();
        deserialized!.JobId.Should().Be("job-123");
        deserialized.Status.Should().Be(ExtractionJobStatus.Completed);
        deserialized.Message.Should().Be("Extraction completed successfully");
        deserialized.Data.Should().NotBeNull();
        deserialized.Error.Should().BeNull();
        deserialized.Usage.Should().NotBeNull();
        deserialized.Usage!.Tokens.Should().Be(100);
        deserialized.Timestamp.Should().Be(new DateTime(2024, 1, 1, 12, 0, 0, DateTimeKind.Utc));
    }

    [Fact]
    public void SerializeExtractionResult_WithFailedStatus_IncludesError()
    {
        // Arrange
        var result = new ExtractionResult
        {
            JobId = "job-456",
            Status = ExtractionJobStatus.Failed,
            Message = "Extraction failed",
            Data = null,
            Error = "Invalid file format",
            Timestamp = DateTime.UtcNow,
        };

        // Act
        var json = JsonSerializer.Serialize(result);
        var deserialized = JsonSerializer.Deserialize<ExtractionResult>(json);

        // Assert
        deserialized.Should().NotBeNull();
        deserialized!.JobId.Should().Be("job-456");
        deserialized.Status.Should().Be(ExtractionJobStatus.Failed);
        deserialized.Error.Should().Be("Invalid file format");
        deserialized.Data.Should().BeNull();
    }

    [Fact]
    public void ExtractionResult_DefaultTimestamp_IsUtcNow()
    {
        // Arrange
        var before = DateTime.UtcNow;

        // Act
        var result = new ExtractionResult
        {
            JobId = "job-789",
            Status = ExtractionJobStatus.Pending,
        };
        var after = DateTime.UtcNow;

        // Assert
        result.Timestamp.Should().BeOnOrAfter(before);
        result.Timestamp.Should().BeOnOrBefore(after);
    }

    [Theory]
    [InlineData(ExtractionJobStatus.Pending)]
    [InlineData(ExtractionJobStatus.InProgress)]
    [InlineData(ExtractionJobStatus.Completed)]
    [InlineData(ExtractionJobStatus.Failed)]
    [InlineData(ExtractionJobStatus.Cancelled)]
    public void SerializeExtractionResult_WithDifferentStatuses_SerializesCorrectly(ExtractionJobStatus status)
    {
        // Arrange
        var result = new ExtractionResult
        {
            JobId = "test-job",
            Status = status,
            Timestamp = DateTime.UtcNow,
        };

        // Act
        var json = JsonSerializer.Serialize(result);
        var deserialized = JsonSerializer.Deserialize<ExtractionResult>(json);

        // Assert
        deserialized.Should().NotBeNull();
        deserialized!.Status.Should().Be(status);
    }

    [Fact]
    public void DeserializeExtractionResult_FromJsonString_ParsesCorrectly()
    {
        // Arrange
        var json = """
        {
            "jobId": "job-999",
            "status": "Completed",
            "message": "Success",
            "data": {
                "extractedField": "value"
            },
            "timestamp": "2024-01-01T12:00:00Z"
        }
        """;

        // Act
        var result = JsonSerializer.Deserialize<ExtractionResult>(json);

        // Assert
        result.Should().NotBeNull();
        result!.JobId.Should().Be("job-999");
        result.Status.Should().Be(ExtractionJobStatus.Completed);
        result.Message.Should().Be("Success");
        result.Data.Should().NotBeNull();
    }
}
