using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemComponents;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Outputs;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Info;

public class CommandContext
{
    public CommandContext(IOutput output)
    {
        Output = output;
        AbsolutePath = string.Empty;
        CurrentPath = "/";
    }

    public IFileSystem? FileSystem { get; set; }

    public string AbsolutePath { get; set; }

    public string CurrentPath { get; set; }

    public bool IsConnected => FileSystem is not null;

    public IOutput Output { get; }
}