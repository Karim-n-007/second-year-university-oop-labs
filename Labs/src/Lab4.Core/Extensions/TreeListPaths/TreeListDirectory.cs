namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Extensions.TreeListPaths;

public class TreeListDirectory
{
    private readonly string _absolutePath;

    private readonly string _currentPath;

    public TreeListDirectory(string absolutePath, string currentPath)
    {
        _absolutePath = absolutePath;
        _currentPath = currentPath;
    }

    public string GetTargetPath()
    {
        string targetPath = _absolutePath;
        if (_currentPath != "/")
            targetPath = _absolutePath.TrimEnd('/') + "/" + _currentPath.TrimStart('/');

        return targetPath;
    }

    public string GetDirectoryName()
    {
        string directoryName;
        if (_currentPath == "/")
        {
            string absolutePathWithoutSeparator = _absolutePath.TrimEnd('/');
            directoryName = Path.GetFileName(absolutePathWithoutSeparator);
        }
        else
        {
            string currentPathWithoutSeparator = _currentPath.TrimEnd('/');
            directoryName = Path.GetFileName(currentPathWithoutSeparator);
        }

        return directoryName;
    }
}