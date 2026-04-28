using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemComponents;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemVisitors;

public interface IFileSystemVisitor
{
    void Visit(FileFileSystem file);

    void Visit(DirectoryFileSystem directory);
}