using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Info;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Extensions.ResolvePathStrategy;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileShow : ICommand
{
    private readonly string _path;
    private readonly string _mode;

    public FileShow(string path, string mode)
    {
        _path = path;
        _mode = mode;
    }

    public CommandResult Execute(CommandContext context)
    {
        if (!context.IsConnected)
            return new CommandResult.NotConnected();

        if (!string.Equals(_mode, "console", StringComparison.OrdinalIgnoreCase))
            return new CommandResult.UnsupportedMode();

        var resolvePath = new ResolvePath(context.CurrentPath, _path);
        string localPath = resolvePath.ResolveLocalPath();
        string absoluteFilePath = BuildAbsolutePath(context.AbsolutePath, localPath);

        try
        {
            string text = File.ReadAllText(absoluteFilePath);
            context.Output.WriteLine(text);
            return new CommandResult.Success();
        }
        catch (FileNotFoundException)
        {
            return new CommandResult.FileNotFound();
        }
        catch (IOException exception)
        {
            return new CommandResult.UnknownException(exception);
        }
    }

    private string BuildAbsolutePath(string absolutePath, string currentPath)
    {
        string absolute = absolutePath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        string current = currentPath.TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

        if (string.IsNullOrWhiteSpace(current))
            return absolute;

        return absolute + Path.DirectorySeparatorChar + current;
    }
}