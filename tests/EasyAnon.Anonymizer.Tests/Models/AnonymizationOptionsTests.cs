// Copyright (c) 2024 EasyAnon Contributors
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using EasyAnon.Anonymizer.Domain.Models;
using FluentAssertions;
using Xunit;

namespace EasyAnon.Anonymizer.Tests.Models;

public class AnonymizationOptionsTests
{
    [Fact]
    public void AnonymizationOptions_DefaultValues_AreSetCorrectly()
    {
        // Act
        var options = new AnonymizationOptions();

        // Assert
        options.RemovePatientName.Should().BeTrue();
        options.RemovePatientId.Should().BeTrue();
        options.RemovePatientBirthDate.Should().BeTrue();
        options.RemoveInstitutionName.Should().BeTrue();
        options.RemovePhysicianNames.Should().BeTrue();
        options.RemoveDates.Should().BeTrue();
        options.RemovePrivateTags.Should().BeTrue();
        options.OverwriteExisting.Should().BeFalse();
        options.PreserveImageData.Should().BeTrue();
        options.OutputPath.Should().BeNull();
    }

    [Fact]
    public void AnonymizationOptions_CanSetCustomValues()
    {
        // Arrange & Act
        var options = new AnonymizationOptions
        {
            RemovePatientName = false,
            RemovePatientId = false,
            OutputPath = "/path/to/output.dcm",
            OverwriteExisting = true
        };

        // Assert
        options.RemovePatientName.Should().BeFalse();
        options.RemovePatientId.Should().BeFalse();
        options.OutputPath.Should().Be("/path/to/output.dcm");
        options.OverwriteExisting.Should().BeTrue();
    }
}

