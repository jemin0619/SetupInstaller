using FluentAssertions;
using SetupInstaller.Domain.Services;
using Xunit;

namespace SetupInstaller.Tests.Domain;

public class FileValidationServiceTests
{
    private readonly FileValidationService _service = new();

    [Fact]
    public void IsFileValid_ValidContent_ReturnsTrue()
    {
        _service.IsFileValid("Some valid content here").Should().BeTrue();
    }

    [Fact]
    public void IsFileValid_EmptyContent_ReturnsFalse()
    {
        _service.IsFileValid(string.Empty).Should().BeFalse();
    }

    [Fact]
    public void IsFileValid_WhitespaceOnly_ReturnsFalse()
    {
        _service.IsFileValid("   ").Should().BeFalse();
    }

    [Fact]
    public void IsFileValid_CorruptionMarker_ReturnsFalse()
    {
        _service.IsFileValid("Content [CORRUPTED] data").Should().BeFalse();
    }
}
