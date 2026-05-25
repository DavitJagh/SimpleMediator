using FluentAssertions;
using SimpleMediator.Domain;

namespace SimpleMediator.UnitTests.Domain;

public class ResultTests
{
    [Fact]
    public void Success_ShouldReturnIsSuccessTrue()
    {
        var result = Result.Success();
        result.IsSuccess.Should().BeTrue();
        result.ErrorMessage.Should().BeNull();
    }

    [Fact]
    public void Failure_ShouldReturnIsSuccessFalseAndErrorMessage()
    {
        var result = Result.Failure("Error occurred");
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Be("Error occurred");
    }
}

public class ResultTTests
{
    [Fact]
    public void Success_ShouldReturnDataAndIsSuccessTrue()
    {
        var result = Result<int>.Success(42);
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().Be(42);
        result.ErrorMessage.Should().BeNull();
    }

    [Fact]
    public void Failure_ShouldReturnIsSuccessFalseAndErrorMessageAndNoData()
    {
        var result = Result<int>.Failure("Failed");
        result.IsSuccess.Should().BeFalse();
        result.Data.Should().Be(default);
        result.ErrorMessage.Should().Be("Failed");
    }
}
