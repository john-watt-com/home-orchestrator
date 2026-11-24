namespace HomeOrchestrator.Worker;

/// <summary>
/// Minimal .env loader for local runs. Does not override variables already set in the environment.
/// </summary>
internal static class DotEnv
{
    public static IEnumerable<string> FindEnvFiles(string startDirectory)
    {
        var dir = new DirectoryInfo(startDirectory);
        while (dir is not null)
        {
            var env = Path.Combine(dir.FullName, ".env");
            var envLocal = Path.Combine(dir.FullName, ".env.local");
            if (File.Exists(env))
            {
                yield return env;
            }

            if (File.Exists(envLocal))
            {
                yield return envLocal;
            }

            if (File.Exists(Path.Combine(dir.FullName, "HomeOrchestrator.sln")))
            {
                yield break;
            }

            dir = dir.Parent;
        }
    }

    public static void LoadIfPresent(string path)
    {
        if (!File.Exists(path))
        {
            return;
        }

        foreach (var rawLine in File.ReadAllLines(path))
        {
            var line = rawLine.Trim();
            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            var eq = line.IndexOf('=');
            if (eq <= 0)
            {
                continue;
            }

            var key = line[..eq].Trim();
            var value = line[(eq + 1)..].Trim().Trim('"');
            if (string.IsNullOrEmpty(key))
            {
                continue;
            }

            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(key)))
            {
                Environment.SetEnvironmentVariable(key, value);
            }
        }
    }
}
