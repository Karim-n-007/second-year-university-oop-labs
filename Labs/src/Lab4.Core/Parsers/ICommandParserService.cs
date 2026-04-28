using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsers;

public interface ICommandParserService
{
    CommandParsingResult Parse(string input);
}