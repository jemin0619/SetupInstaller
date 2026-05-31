using FluentAssertions;
using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.ValueObjects;

namespace SetupInstaller.Tests.Domain;

public class SpecItemParsingTests
{
    [Theory]
    [InlineData("true", true)]
    [InlineData("false", false)]
    public void TryGetValue_Bool_Parses(string raw, bool expected)
    {
        var item = new SpecItem { Name = "enabled", Value = raw };

        var success = item.TryGetValue<bool>(out var parsed);

        success.Should().BeTrue();
        parsed.Should().Be(expected);
    }

    [Fact]
    public void TryGetValue_Enum_Parses_By_Name()
    {
        var item = new SpecItem { Name = "condition", Value = "ShouldNotBe" };

        var success = item.TryGetValue<IniRuleCondition>(out var parsed);

        success.Should().BeTrue();
        parsed.Should().Be(IniRuleCondition.ShouldNotBe);
    }

    [Fact]
    public void GetValueOrDefault_Invalid_Number_Returns_Default()
    {
        var item = new SpecItem { Name = "count", Value = "not-a-number" };

        var parsed = item.GetValueOrDefault(10);

        parsed.Should().Be(10);
    }

    [Fact]
    public void TryGetValue_ComplexType_Parses_Json()
    {
        var item = new SpecItem { Name = "remote", Value = """{"IpAddress":"1.2.3.4","Account":"admin","Password":"pw"}""" };

        var success = item.TryGetValue<RemotePcInfo>(out var parsed);

        success.Should().BeTrue();
        parsed.Should().NotBeNull();
        parsed!.IpAddress.Should().Be("1.2.3.4");
    }
}
