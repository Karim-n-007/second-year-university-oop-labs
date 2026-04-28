using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Info;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Extensions.ResolvePathStrategy;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileRename : ICommand
{
    private readonly string _path;
    private readonly string _newName;

    public FileRename(string path, string newName)
    {
        _path = path;
        _newName = newName;
    }

    public CommandResult Execute(CommandContext context)
    {
        if (!context.IsConnected)
            return new CommandResult.NotConnected();

        var resolvePart = new ResolvePath(context.CurrentPath, _path);
        string localPath = resolvePart.ResolveLocalPath();
        string absoluteOldPath = BuildAbsolutePath(context.AbsolutePath, localPath);

        string? directory = Path.GetDirectoryName(absoluteOldPath);
        if (string.IsNullOrWhiteSpace(directory))
        {
            var exception = new IOException("file renamge: cannot determine directory");
            return new CommandResult.UnknownException(exception);
        }

        string absoluteNewPath = Path.Combine(directory, _newName);
        File.Move(absoluteOldPath, absoluteNewPath);

        return new CommandResult.Success();
    }

    private string BuildAbsolutePath(string absolutePath, string localPath)
    {
        string absolute = absolutePath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        string local = localPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

        if (string.IsNullOrWhiteSpace(local))
            return absolute;

        return Path.Combine(local, absolute);
    }
}