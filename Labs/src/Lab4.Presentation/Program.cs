using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Info;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Factory;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Outputs;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation;

public static class Program
{
    public static void Main(string[] args)
    {
        var output = new ConsoleOutput();
        var context = new CommandContext(output);

        var factory = new DefaultCommandParserFactory();
        ICommandParserService parser = factory.CreateParser();

        while (true)
        {
            string? line = Console.ReadLine();
            if (line is null)
                break;

            if (string.Equals(line, "quit", StringComparison.OrdinalIgnoreCase))
                break;

            CommandParsingResult result = parser.Parse(line);

            switch (result)
            {
                case CommandParsingResult.Success success:
                    success.Command.Execute(context);
                    break;

                case CommandParsingResult.Failed failed:
                    context.Output.WriteLine(failed.ErrorMessage);
                    break;

                case CommandParsingResult.NotRecognized:
                    context.Output.WriteLine("unknown command");
                    break;
            }
        }
    }
}