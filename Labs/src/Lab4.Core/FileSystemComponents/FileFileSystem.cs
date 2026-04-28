using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemVisitors;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemComponents;

public class FileFileSystem : IFileSystemComponent
{
    public FileFileSystem(string name, string path)
    {
        Name = name;
        Path = path;
    }

    public string Name { get; }

    public string Path { get; }

    public void Accept(IFileSystemVisitor visitor)
    {
        visitor.Visit(this);
    }
}