using FluentAssertions;
using SetupInstaller.Domain.Services;
using SetupInstaller.Domain.ValueObjects;
using Xunit;

namespace SetupInstaller.Tests.Domain;

public class ComboBoxResolutionServiceTests
{
    private readonly ComboBoxResolutionService _service = new();

    [Fact]
    public void Resolve_MatchingValue_ReturnsComboItem()
    {
        var mappings = new[]
        {
            new ComboBoxMapping { ConfigKey = "type", RecognizedValue = "TypeA", MappedComboItem = "ComboItemA" },
            new ComboBoxMapping { ConfigKey = "type", RecognizedValue = "TypeB", MappedComboItem = "ComboItemB" }
        };

        var result = _service.Resolve("TypeA", mappings);

        result.Should().Be("ComboItemA");
    }

    [Fact]
    public void Resolve_CaseInsensitive_MatchesCorrectly()
    {
        var mappings = new[]
        {
            new ComboBoxMapping { RecognizedValue = "TYPEA", MappedComboItem = "ComboItemA" }
        };

        var result = _service.Resolve("typea", mappings);

        result.Should().Be("ComboItemA");
    }

    [Fact]
    public void Resolve_NoMatch_ReturnsNull()
    {
        var mappings = new[]
        {
            new ComboBoxMapping { RecognizedValue = "TypeA", MappedComboItem = "ComboItemA" }
        };

        var result = _service.Resolve("TypeX", mappings);

        result.Should().BeNull();
    }

    [Fact]
    public void Resolve_EmptyMappings_ReturnsNull()
    {
        var result = _service.Resolve("anything", Array.Empty<ComboBoxMapping>());
        result.Should().BeNull();
    }
}
