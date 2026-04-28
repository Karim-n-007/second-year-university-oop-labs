namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsers;

public interface ICommandParserLink : ICommandParserService
{
    ICommandParserLink AddNext(ICommandParserLink link);
}