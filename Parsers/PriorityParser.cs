using LanguageExt;
using static LanguageExt.Prelude;

namespace Parsers;

public static class PriorityParser
{
    public static Validation<ErrorDetails, Priority> Parse(string input) =>
        Enum.TryParse<Priority>(input, true, out var result) && Enum.IsDefined(typeof(Priority), result)
            ? Success<ErrorDetails, Priority>(result)
            : Fail<ErrorDetails, Priority>(new ErrorDetails(400, "Invalid Priority Value", input));

    public static Validation<Seq<ErrorDetails>, Seq<Priority>> ParseAll(IEnumerable<string> inputs)
        => ParseAll(inputs, Parse);

    private static Validation<Seq<TError>, Seq<TResult>> ParseAll<TInput,TError,TResult>(
        IEnumerable<TInput> inputs,
        Func<TInput,Validation<TError, TResult>> selector)
    {
        var all = inputs.Select(selector);
        var result=FoldValidations(all);
        return result;
    }
    
    private static Validation<Seq<TError>, Seq<TResult>> FoldValidations<TError, TResult>(IEnumerable<Validation<TError, TResult>> validations)
    {
        var all = validations
            .ToSeq()
            .Select(LiftToSeq)
            .Fold(
                Success<Seq<TError>, Seq<TResult>>(Seq<TResult>()),
                (acc, item) => (acc, item).Apply((s1, s2) => s1 + s2));
        return all;

        Validation<Seq<TError>, Seq<TResult>> LiftToSeq(Validation<TError, TResult> v) 
            => v.BiMap(p => Seq([p]), e => Seq([e]));
    }
    
}