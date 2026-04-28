using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Info;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Extensions.ResolvePathStrategy;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileMove : ICommand
{
    private readonly string _sourcePath;
    private readonly string _destinationPath;

    public FileMove(string sourcePath, string destinationPath)
    {
        _sourcePath = sourcePath;
        _destinationPath = destinationPath;
    }

    public CommandResult Execute(CommandContext context)
    {
        if (!context.IsConnected)
            return new CommandResult.NotConnected();

        var sourceResolver = new ResolvePath(context.CurrentPath, _sourcePath);
        string sourceLocalPath = sourceResolver.ResolveLocalPath();

        var destinationResolver = new ResolvePath(context.CurrentPath, _destinationPath);
        string destinationLocalPath = destinationResolver.ResolveLocalPath();

        string sourceAbsolutePath = BuildAbsolutePath(context.AbsolutePath, sourceLocalPath);
        string destinationDirectoryAbsolutePath = BuildAbsolutePath(context.AbsolutePath, destinationLocalPath);

        string fileName = Path.GetFileName(sourceLocalPath);
        string destinationFileAbsolutePath = Path.Combine(destinationDirectoryAbsolutePath, fileName);

        File.Move(sourceAbsolutePath, destinationFileAbsolutePath);
        return new CommandResult.Success();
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