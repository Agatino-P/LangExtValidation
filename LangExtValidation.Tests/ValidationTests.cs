using FluentAssertions;
using LanguageExt;
using Parsers;

namespace LangExtValidation.Tests;

public class ValidationTests
{
    [Fact]
    public void Should_Return_Success_When_Input_Is_Valid()
    {
        var input = "High";

        var result = PriorityParser.Parse(input);

        result.IsSuccess.Should().BeTrue();
        result.IfSuccess(priority => priority.Should().Be(Priority.High));
    }

    [Fact]
    public void Should_Fail_When_Input_Is_Invalid()
    {
        string input = "InvalidValue";

        Validation<ErrorDetails, Priority> result = PriorityParser.Parse(input);

        result.IsFail.Should().BeTrue();
        result.IfFail(errors =>
        {
            errors.Should().HaveCount(1);
            errors.First().Code.Should().Be(400);
            errors.First().RawValue.Should().Be(input);
        });
    }
    
    [Fact]
    public void Should_Fail_When_Input_Is_Numeric_String_Out_Of_Range()
    {
        var input = "999999"; 

        var result = PriorityParser.Parse(input);

        result.IsFail.Should().BeTrue();
        result.IfFail(errors =>
        {
            var error = errors.First();
            error.Code.Should().Be(400);
            error.RawValue.Should().Be(input);
        });
    }

    [Fact]
    public void Should_Collect_AllParses()
    {
        Validation<Seq<ErrorDetails>, Seq<Priority>> actual= PriorityParser.ParseAll(["High", "Medium", "Low"]);
        actual.IsSuccess.Should().BeTrue();
        actual.IfSuccess(priorities =>priorities.Count.Should().Be(3));
    }
    
    [Fact]
    public void Should_Collect_AllErrors()
    {
        Validation<Seq<ErrorDetails>, Seq<Priority>> actual= PriorityParser.ParseAll(["High!", "Medium!", "Low!"]);
        actual.IsFail.Should().BeTrue();
        actual.IfFail(errors =>errors.Count.Should().Be(3));
    }
    
    [Fact]
    public void Should_Collect_OnlyErrors()
    {
        Validation<Seq<ErrorDetails>, Seq<Priority>> actual= PriorityParser.ParseAll(["High", "Medium!", "Low!"]);
        actual.IsFail.Should().BeTrue();
        actual.IfFail(errors =>errors.Count.Should().Be(2));
    }


}