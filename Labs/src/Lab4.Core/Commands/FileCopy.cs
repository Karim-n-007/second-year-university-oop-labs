using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Info;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Extensions.ResolvePathStrategy;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileCopy : ICommand
{
    private readonly string _sourcePath;
    private readonly string _destinationPath;

    public FileCopy(string sourcePath, string destinationPath)
    {
        _sourcePath = sourcePath;
        _destinationPath = destinationPath;
    }

    public CommandResult Execute(CommandContext context)
    {
        if (!context.IsConnected)
            return new CommandResult.NotConnected();

        if (context.FileSystem is null)
            return new CommandResult.NotConnected();

        var resolveLocalPath = new ResolvePath(context.CurrentPath, _sourcePath);
        var resolveDestinationPath = new ResolvePath(context.CurrentPath, _destinationPath);
        string sourceLocalPath = resolveLocalPath.ResolveLocalPath();
        string destinationLocalPath = resolveDestinationPath.ResolveLocalPath();

        string sourceAbsolutePath = BuildAbsolutePath(context.AbsolutePath, sourceLocalPath);
        string destinationDirectoryAbsolutePath = BuildAbsolutePath(context.AbsolutePath, destinationLocalPath);

        string fileName = Path.GetFileName(sourceAbsolutePath);
        string destinationFileAbsolutePath = Path.Combine(destinationDirectoryAbsolutePath, fileName);

        File.Copy(sourceAbsolutePath, destinationFileAbsolutePath);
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