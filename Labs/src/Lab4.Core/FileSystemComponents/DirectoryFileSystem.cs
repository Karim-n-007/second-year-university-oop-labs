using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemVisitors;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemComponents;

public class DirectoryFileSystem : IFileSystemComponent
{
    public DirectoryFileSystem(string name, string path, IFileSystem fileSystem)
    {
        Name = name;
        Path = path;
        _fileSystem = fileSystem;
    }

    private readonly IFileSystem _fileSystem;

    public string Name { get; }

    public string Path { get; }

    public IEnumerable<IFileSystemComponent> EnumerateChildren()
    {
        return _fileSystem.EnumerateDirectory(Path);
    }

    public void Accept(IFileSystemVisitor visitor)
    {
        visitor.Visit(this);
    }
}