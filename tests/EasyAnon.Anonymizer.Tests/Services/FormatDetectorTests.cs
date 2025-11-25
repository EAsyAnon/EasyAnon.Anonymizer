// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using EasyAnon.Anonymizer.Domain.Models;
using EasyAnon.Anonymizer.Application.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace EasyAnon.Anonymizer.Tests.Services;

public class FormatDetectorTests
{
    private readonly Mock<ILogger<FormatDetector>> _loggerMock;
    private readonly FormatDetector _formatDetector;

    public FormatDetectorTests()
    {
        _loggerMock = new Mock<ILogger<FormatDetector>>();
        _formatDetector = new FormatDetector(_loggerMock.Object);
    }

    [Theory]
    [InlineData("test.dcm", WsiFormat.Dicom)]
    [InlineData("test.DCM", WsiFormat.Dicom)]
    [InlineData("test.svs", WsiFormat.Svs)]
    [InlineData("test.ndpi", WsiFormat.Ndpi)]
    [InlineData("test.mrxs", WsiFormat.Mrxs)]
    [InlineData("test.tiff", WsiFormat.Tiff)]
    [InlineData("test.tif", WsiFormat.Tiff)]
    [InlineData("test.unknown", WsiFormat.Unknown)]
    public void DetectFormat_WithVariousExtensions_ReturnsCorrectFormat(string fileName, WsiFormat expectedFormat)
    {
        // Arrange
        var filePath = Path.Combine(Path.GetTempPath(), fileName);

        // Create empty file
        try
        {
            File.WriteAllText(filePath, string.Empty);

            // Act
            var result = _formatDetector.DetectFormat(filePath);

            // Assert
            result.Should().Be(expectedFormat);
        }
        finally
        {
            // Cleanup
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }

    [Fact]
    public void DetectFormat_WithNullPath_ReturnsUnknown()
    {
        // Act
        var result = _formatDetector.DetectFormat(null!);

        // Assert
        result.Should().Be(WsiFormat.Unknown);
    }

    [Fact]
    public void DetectFormat_WithEmptyPath_ReturnsUnknown()
    {
        // Act
        var result = _formatDetector.DetectFormat(string.Empty);

        // Assert
        result.Should().Be(WsiFormat.Unknown);
    }

    [Fact]
    public void DetectFormat_WithNonExistentFile_ReturnsUnknown()
    {
        // Arrange
        var nonExistentPath = Path.Combine(Path.GetTempPath(), "nonexistent.dcm");

        // Act
        var result = _formatDetector.DetectFormat(nonExistentPath);

        // Assert
        result.Should().Be(WsiFormat.Unknown);
    }
}

