using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Info;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Extensions.ResolvePathStrategy;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileDelete : ICommand
{
    private readonly string _path;

    public FileDelete(string path)
    {
        _path = path;
    }

    public CommandResult Execute(CommandContext context)
    {
        if (!context.IsConnected)
            return new CommandResult.NotConnected();

        var resolvePath = new ResolvePath(context.CurrentPath, _path);
        string localPath = resolvePath.ResolveLocalPath();
        string absoluteFilePath = BuildAbsolutePath(context.AbsolutePath, localPath);

        File.Delete(absoluteFilePath);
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