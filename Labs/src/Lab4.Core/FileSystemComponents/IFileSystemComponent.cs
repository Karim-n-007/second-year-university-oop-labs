using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemVisitors;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemComponents;

public interface IFileSystemComponent
{
    string Name { get; }

    void Accept(IFileSystemVisitor visitor);
}