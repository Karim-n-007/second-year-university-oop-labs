namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemComponents;

public class LocalFileSystem : IFileSystem
{
    public IEnumerable<IFileSystemComponent> EnumerateDirectory(string absolutePath)
    {
        IEnumerable<string> directoriesPath = Directory.EnumerateDirectories(absolutePath);

        foreach (string path in directoriesPath)
        {
            string directoryName = Path.GetFileName(path);
            yield return new DirectoryFileSystem(directoryName, path, this);
        }

        IEnumerable<string> filesPath = Directory.EnumerateFiles(absolutePath);

        foreach (string path in filesPath)
        {
            string fileName = Path.GetFileName(path);
            yield return new FileFileSystem(fileName, path);
        }
    }

    public string ReadFile(string absolutePath)
    {
        return File.ReadAllText(absolutePath);
    }

    public void FileMove(string sourcePath, string destinationPath)
    {
        File.Move(sourcePath, destinationPath);
    }

    public void CopyFile(string absolutePath, string destinationPath)
    {
        File.Copy(absolutePath, destinationPath);
    }

    public void DeleteFile(string absolutePath)
    {
        File.Delete(absolutePath);
    }

    public void RenameFile(string sourcePath, string newName)
    {
        string directory = Path.GetDirectoryName(sourcePath) ?? string.Empty;
        string destination = Path.Combine(directory, newName);
        File.Move(sourcePath, destination);
    }
}