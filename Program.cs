var tests = new[]
      {
            ("/usr/bin/../bin/./scripts/../", "/usr/bin"),
            ("/home/", "/home"),
            ("/../", "/"),
            ("/home//foo/", "/home/foo"),
            ("/a/./b/../../c/", "/c"),
            ("/", "/"),
            ("", "/")
        };

foreach (var (input, expected) in tests)
{
    string ans = PathNormalizer.ShortestPath(input);
    bool ok = ans == expected;
    Console.WriteLine($"\"{input}\" → \"{ans}\"  {(ok ? "OK" : "FAIL")}");
}

public class PathNormalizer
{
    public static string ShortestPath(string path)
    {
        if (string.IsNullOrEmpty(path)) return "/";

        var stack = new Stack<string>();
        var parts = path.Split('/', StringSplitOptions.RemoveEmptyEntries);

        foreach (var part in parts)
        {
            if (part == "." || string.IsNullOrEmpty(part))
                continue;
            if (part == "..")
            {
                if (stack.Count > 0)
                    stack.Pop();
            }
            else
            {
                stack.Push(part);
            }
        }

        // Rebuild path in reverse order
        var result = new List<string>(stack.Count);
        while (stack.Count > 0)
            result.Add(stack.Pop());

        return "/" + string.Join("/", result.ToArray());
    }
}