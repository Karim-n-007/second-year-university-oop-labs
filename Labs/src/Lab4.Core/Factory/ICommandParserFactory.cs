using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Factory;

public interface ICommandParserFactory
{
    ICommandParserService CreateParser();
}