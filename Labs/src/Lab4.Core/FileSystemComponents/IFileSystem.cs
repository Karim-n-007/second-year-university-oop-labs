namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemComponents;

public interface IFileSystem
{
    IEnumerable<IFileSystemComponent> EnumerateDirectory(string absolutePath);

    string ReadFile(string absolutePath);

    void FileMove(string sourcePath, string destinationPath);

    void CopyFile(string absolutePath, string destinationPath);

    void DeleteFile(string absolutePath);

    void RenameFile(string sourcePath, string newName);
}