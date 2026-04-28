using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemComponents;
using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemVisitors;

public class FormattingVisitor : IFileSystemVisitor
{
    private readonly int _maxDepth;

    private readonly StringBuilder _treeBuilder;

    private int _padding;

    public FormattingVisitor(int maxDepth)
    {
        _maxDepth = maxDepth;
        _treeBuilder = new StringBuilder();
        _padding = 0;
    }

    public string GetFormattedTree()
    {
        string tree = _treeBuilder.ToString();
        return tree;
    }

    public void Visit(FileFileSystem file)
    {
        _treeBuilder.Append(' ', _padding * 4);
        _treeBuilder.AppendLine(file.Name);
    }

    public void Visit(DirectoryFileSystem directory)
    {
        _treeBuilder.Append(' ', _padding * 4);
        _treeBuilder.AppendLine(directory.Name);

        if (_padding >= _maxDepth) return;

        _padding++;

        foreach (IFileSystemComponent component in directory.EnumerateChildren())
        {
            component.Accept(this);
        }

        _padding--;
    }
}