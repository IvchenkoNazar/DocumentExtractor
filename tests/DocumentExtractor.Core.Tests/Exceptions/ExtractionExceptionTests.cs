// Copyright (c) Nazar Ivchenko. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using DocumentExtractor.Core.Exceptions;
using FluentAssertions;
using Xunit;

namespace DocumentExtractor.Core.Tests.Exceptions;

/// <summary>
/// Unit tests for <see cref="ExtractionException"/>.
/// </summary>
public class ExtractionExceptionTests
{
    [Fact]
    public void Constructor_WithMessage_CreatesException()
    {
        // Arrange
        var message = "Extraction failed";

        // Act
        var exception = new ExtractionException(message);

        // Assert
        exception.Message.Should().Be(message);
        exception.JobId.Should().BeNull();
        exception.StatusCode.Should().BeNull();
        exception.InnerException.Should().BeNull();
    }

    [Fact]
    public void Constructor_WithMessageAndInnerException_CreatesException()
    {
        // Arrange
        var message = "Extraction failed";
        var innerException = new InvalidOperationException("Inner error");

        // Act
        var exception = new ExtractionException(message, innerException);

        // Assert
        exception.Message.Should().Be(message);
        exception.InnerException.Should().Be(innerException);
        exception.JobId.Should().BeNull();
        exception.StatusCode.Should().BeNull();
    }

    [Fact]
    public void Constructor_WithMessageAndJobId_CreatesException()
    {
        // Arrange
        var message = "Job failed";
        var jobId = "job-123";

        // Act
        var exception = new ExtractionException(message, jobId);

        // Assert
        exception.Message.Should().Be(message);
        exception.JobId.Should().Be(jobId);
        exception.StatusCode.Should().BeNull();
    }

    [Fact]
    public void Constructor_WithMessageJobIdAndStatusCode_CreatesException()
    {
        // Arrange
        var message = "API request failed";
        var jobId = "job-456";
        var statusCode = 404;

        // Act
        var exception = new ExtractionException(message, jobId, statusCode);

        // Assert
        exception.Message.Should().Be(message);
        exception.JobId.Should().Be(jobId);
        exception.StatusCode.Should().Be(statusCode);
    }

    [Fact]
    public void ExtractionException_IsException_InheritsFromException()
    {
        // Arrange
        var exception = new ExtractionException("Test");

        // Act & Assert
        exception.Should().BeAssignableTo<Exception>();
    }

    [Theory]
    [InlineData(404)]
    [InlineData(500)]
    [InlineData(503)]
    public void Constructor_WithDifferentStatusCodes_StoresCorrectly(int statusCode)
    {
        // Arrange & Act
        var exception = new ExtractionException("Error", "job-123", statusCode);

        // Assert
        exception.StatusCode.Should().Be(statusCode);
    }

    [Fact]
    public void ExtractionException_CanBeCaught_AsBaseException()
    {
        // Arrange
        Exception? caughtException = null;

        // Act
        try
        {
            throw new ExtractionException("Test error", "job-789", 500);
        }
        catch (Exception ex)
        {
            caughtException = ex;
        }

        // Assert
        caughtException.Should().NotBeNull();
        caughtException.Should().BeOfType<ExtractionException>();
        var extractionEx = caughtException as ExtractionException;
        extractionEx!.JobId.Should().Be("job-789");
        extractionEx.StatusCode.Should().Be(500);
    }
}
