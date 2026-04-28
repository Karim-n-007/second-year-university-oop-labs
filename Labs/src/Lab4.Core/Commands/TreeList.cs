using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Info;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Extensions.TreeListPaths;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemComponents;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemVisitors;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class TreeList : ICommand
{
    private readonly int _depth;

    public TreeList(int depth)
    {
        _depth = depth;
    }

    public CommandResult Execute(CommandContext context)
    {
        var treeListDirectory = new TreeListDirectory(context.AbsolutePath, context.CurrentPath);

        if (!context.IsConnected)
            return new CommandResult.NotConnected();

        string targetPath = treeListDirectory.GetTargetPath();
        string directoryName = treeListDirectory.GetDirectoryName();

        if (context.FileSystem == null)
            return new CommandResult.NotConnected();

        var directory = new DirectoryFileSystem(directoryName, targetPath, context.FileSystem);
        var visitor = new FormattingVisitor(_depth);

        directory.Accept(visitor);
        string tree = visitor.GetFormattedTree();

        context.Output.WriteLine(tree);

        return new CommandResult.Success();
    }
}