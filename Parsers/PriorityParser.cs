using LanguageExt;
using static LanguageExt.Prelude;

namespace Parsers;

public class PriorityParser
{
    public Validation<ErrorDetails, Priority> Parse(string input)
    {
        if (Enum.TryParse<Priority>(input, true, out var result) && Enum.IsDefined(typeof(Priority), result))
        {
            return Success<ErrorDetails, Priority>(result);
        }
    
        return Fail<ErrorDetails, Priority>(new ErrorDetails(400, "Invalid Priority Value", input));
    }
}