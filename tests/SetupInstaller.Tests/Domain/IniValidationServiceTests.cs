using FluentAssertions;
using SetupInstaller.Domain.Services;
using SetupInstaller.Domain.ValueObjects;
using Xunit;

namespace SetupInstaller.Tests.Domain;

public class IniValidationServiceTests
{
    private readonly IniValidationService _service = new();

    [Fact]
    public void Validate_AllRulesPassed_ReturnsValid()
    {
        var iniData = new Dictionary<string, Dictionary<string, string>>
        {
            ["Section1"] = new() { ["Key1"] = "ExpectedValue" }
        };

        var rules = new[]
        {
            new IniValidationRule { Section = "Section1", Key = "Key1", Value = "ExpectedValue", Condition = IniRuleCondition.ShouldBe }
        };

        var (isValid, failed) = _service.Validate(iniData, rules);

        isValid.Should().BeTrue();
        failed.Should().BeEmpty();
    }

    [Fact]
    public void Validate_RuleFailedShouldBe_ReturnsInvalid()
    {
        var iniData = new Dictionary<string, Dictionary<string, string>>
        {
            ["Section1"] = new() { ["Key1"] = "WrongValue" }
        };

        var rules = new[]
        {
            new IniValidationRule { Section = "Section1", Key = "Key1", Value = "ExpectedValue", Condition = IniRuleCondition.ShouldBe }
        };

        var (isValid, failed) = _service.Validate(iniData, rules);

        isValid.Should().BeFalse();
        failed.Should().HaveCount(1);
    }

    [Fact]
    public void Validate_ShouldNotBeRulePassed_ReturnsValid()
    {
        var iniData = new Dictionary<string, Dictionary<string, string>>
        {
            ["Section1"] = new() { ["Key1"] = "OtherValue" }
        };

        var rules = new[]
        {
            new IniValidationRule { Section = "Section1", Key = "Key1", Value = "ForbiddenValue", Condition = IniRuleCondition.ShouldNotBe }
        };

        var (isValid, failed) = _service.Validate(iniData, rules);

        isValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_MissingKey_ReturnsInvalidForShouldBe()
    {
        var iniData = new Dictionary<string, Dictionary<string, string>>();
        var rules = new[]
        {
            new IniValidationRule { Section = "Missing", Key = "Key", Value = "Val", Condition = IniRuleCondition.ShouldBe }
        };

        var (isValid, _) = _service.Validate(iniData, rules);
        isValid.Should().BeFalse();
    }
}
