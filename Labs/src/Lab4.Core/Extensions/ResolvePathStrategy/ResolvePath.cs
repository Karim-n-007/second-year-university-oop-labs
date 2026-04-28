namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Extensions.ResolvePathStrategy;

public class ResolvePath
{
    private readonly string _inputPath;
    private string _currentLocalPath;

    public ResolvePath(string currentLocalPath, string inputPath)
    {
        _currentLocalPath = currentLocalPath;
        _inputPath = inputPath;
    }

    public string ResolveLocalPath()
    {
        if (string.IsNullOrWhiteSpace(_currentLocalPath))
            _currentLocalPath = "/";

        var components = new List<string>();
        AddComponentsIfCurrentPathIsNotNull(components);

        var parts = new List<string>();
        AddPartsIfInputPathIsNotNull(parts);

        foreach (string part in parts)
        {
            if (string.IsNullOrWhiteSpace(part) || part == ".")
                continue;

            ParseCommands(components, part);
        }

        if (components.Count == 0)
            return "/";

        return "/" + string.Join("/", components);
    }

    private void AddComponentsIfCurrentPathIsNotNull(List<string> components)
    {
        bool isPathAbsolute = _inputPath.StartsWith('/');
        if (isPathAbsolute)
            return;

        string currentPathWithoutSeparator = _currentLocalPath.Trim('/');
        if (string.IsNullOrWhiteSpace(currentPathWithoutSeparator))
            return;

        foreach (string part in currentPathWithoutSeparator.Split('/'))
        {
            components.Add(part);
        }
    }

    private void AddPartsIfInputPathIsNotNull(List<string> parts)
    {
        string inputPathWithoutSeparator = _inputPath.Trim('/');
        if (string.IsNullOrEmpty(inputPathWithoutSeparator))
            return;

        foreach (string part in inputPathWithoutSeparator.Split('/'))
        {
            parts.Add(part);
        }
    }

    private void ParseCommands(List<string> components, string part)
    {
        if (part == "..")
        {
            if (components.Count > 0)
                components.Remove(components.ElementAt(components.Count - 1));

            return;
        }

        components.Add(part);
    }
}