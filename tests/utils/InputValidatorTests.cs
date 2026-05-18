using TaskCli.Utils;

namespace TaskCli.Tests.Utils;

public class InputValidatorTests
{
    // --- ValidateTitle ---

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ValidateTitle_RejectsEmptyOrWhitespace(string? title)
    {
        var error = InputValidator.ValidateTitle(title);
        Assert.Equal("Title cannot be empty.", error);
    }

    [Fact]
    public void ValidateTitle_AcceptsNonEmptyTitle()
    {
        Assert.Null(InputValidator.ValidateTitle("Buy milk"));
    }

    // --- ValidatePriority ---

    [Theory]
    [InlineData("low")]
    [InlineData("medium")]
    [InlineData("high")]
    public void ValidatePriority_AcceptsValidValues(string priority)
    {
        Assert.Null(InputValidator.ValidatePriority(priority));
    }

    [Fact]
    public void ValidatePriority_AcceptsNull()
    {
        Assert.Null(InputValidator.ValidatePriority(null));
    }

    [Fact]
    public void ValidatePriority_RejectsInvalidValue()
    {
        var error = InputValidator.ValidatePriority("urgente");
        Assert.Equal("Invalid priority 'urgente'. Valid values: low, medium, high.", error);
    }

    // --- ValidateStatus ---

    [Theory]
    [InlineData("pending")]
    [InlineData("in-progress")]
    [InlineData("done")]
    public void ValidateStatus_AcceptsValidValues(string status)
    {
        Assert.Null(InputValidator.ValidateStatus(status));
    }

    [Fact]
    public void ValidateStatus_AcceptsNull()
    {
        Assert.Null(InputValidator.ValidateStatus(null));
    }

    [Fact]
    public void ValidateStatus_RejectsInvalidValue()
    {
        var error = InputValidator.ValidateStatus("active");
        Assert.Equal("Invalid status 'active'. Valid values: pending, in-progress, done.", error);
    }

    // --- ValidateId ---

    [Theory]
    [InlineData("1", 1)]
    [InlineData("42", 42)]
    public void ValidateId_AcceptsPositiveIntegers(string raw, long expected)
    {
        var (id, error) = InputValidator.ValidateId(raw);
        Assert.Null(error);
        Assert.Equal(expected, id);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("abc")]
    [InlineData("1.5")]
    public void ValidateId_RejectsInvalidValues(string? raw)
    {
        var (_, error) = InputValidator.ValidateId(raw);
        Assert.Equal("ID must be a positive integer.", error);
    }

    // --- ValidateUpdateArgs ---

    [Fact]
    public void ValidateUpdateArgs_RejectsWhenBothNull()
    {
        var error = InputValidator.ValidateUpdateArgs(null, null);
        Assert.Equal("Specify at least --title or --priority to update.", error);
    }

    [Fact]
    public void ValidateUpdateArgs_AcceptsWhenTitleProvided()
    {
        Assert.Null(InputValidator.ValidateUpdateArgs("New title", null));
    }

    [Fact]
    public void ValidateUpdateArgs_AcceptsWhenPriorityProvided()
    {
        Assert.Null(InputValidator.ValidateUpdateArgs(null, "high"));
    }
}
