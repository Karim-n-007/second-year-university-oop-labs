using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Factory;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests;

public class ParserTests
{
    private readonly ICommandParserService _parser;

    public ParserTests()
    {
        var factory = new DefaultCommandParserFactory();
        _parser = factory.CreateParser();
    }

    [Fact]
    public void ParseTreeListWithoutDepthShouldReturnTreeListWithDefaultDepth()
    {
        string input = "tree list";

        CommandParsingResult result = _parser.Parse(input);

        CommandParsingResult.Success success = Assert.IsType<CommandParsingResult.Success>(result);
        Assert.IsType<TreeList>(success.Command);
    }

    [Fact]
    public void ParseFileShoWithPathShouldReturnFileShowCommand()
    {
        string input = "file show file.txt";

        CommandParsingResult result = _parser.Parse(input);

        CommandParsingResult.Success success = Assert.IsType<CommandParsingResult.Success>(result);
        Assert.IsType<FileShow>(success.Command);
    }

    [Fact]
    public void ParseConnecWithoutAddressShouldReturnFailed()
    {
        string input = "connect";

        CommandParsingResult result = _parser.Parse(input);

        CommandParsingResult.Failed failed = Assert.IsType<CommandParsingResult.Failed>(result);
        Assert.Equal("connect: Address is not specified", failed.ErrorMessage);
    }

    [Fact]
    public void ParseUnknownCommandShouldReturnNotRecognized()
    {
        string input = "some text";

        CommandParsingResult result = _parser.Parse(input);

        Assert.IsType<CommandParsingResult.NotRecognized>(result);
    }

    [Fact]
    public void ParseTreeWithoutDepthFlagShouldFailed()
    {
        string input = "tree list 5";

        CommandParsingResult result = _parser.Parse(input);

        CommandParsingResult.Failed failed = Assert.IsType<CommandParsingResult.Failed>(result);
        Assert.Equal("tree list: you need to specify depth", failed.ErrorMessage);
    }
}