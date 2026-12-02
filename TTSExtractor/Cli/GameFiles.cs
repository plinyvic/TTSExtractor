using Newtonsoft.Json.Linq;

namespace TTSExtractor.Cli
{
    /// <summary>
    /// Finds the original game files the configs need and copies them into the Assets folder.
    /// </summary>
    public static class GameFiles
    {
        public const string UfoFolder = "xcom1";
        public const string TftdFolder = "xcom2";

        private static readonly string[] _RootMarkers = { "GEOGRAPH", "UFOGRAPH" };

        /// <summary>
        /// Every game file the configs read, as paths below Assets/xcom1 or Assets/xcom2.
        /// </summary>
        public static Dictionary<string, SortedSet<string>> ReferencedFiles(string configDirectory)
        {
            var files = new Dictionary<string, SortedSet<string>>(StringComparer.OrdinalIgnoreCase)
            {
                [UfoFolder] = new SortedSet<string>(StringComparer.OrdinalIgnoreCase),
                [TftdFolder] = new SortedSet<string>(StringComparer.OrdinalIgnoreCase)
            };

            foreach (string config in Directory.GetFiles(configDirectory, "*.json"))
            {
                if (JToken.Parse(File.ReadAllText(config)) is not JArray entries)
                {
                    continue;
                }

                foreach (JToken entry in entries)
                {
                    string source = entry["SourceFile"]?.Value<string>()?.Replace('\\', '/');
                    if (source == null || !source.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    string[] parts = source.Split('/', 3);
                    if (parts.Length == 3 && files.TryGetValue(parts[1], out SortedSet<string> set))
                    {
                        set.Add(parts[2]);
                    }
                }
            }

            return files;
        }

        /// <summary>
        /// Finds the folder that holds the game's GEOGRAPH and UFOGRAPH folders, looking up to two levels down.
        /// </summary>
        public static string FindGameRoot(string directory)
        {
            if (!Directory.Exists(directory))
            {
                return null;
            }

            var level = new List<string> { directory };
            for (int depth = 0; depth <= 2; depth++)
            {
                string found = level.FirstOrDefault(IsGameRoot);
                if (found != null)
                {
                    return found;
                }

                level = level.SelectMany(SafeSubdirectories).ToList();
            }

            return null;
        }

        private static IEnumerable<string> SafeSubdirectories(string directory)
        {
            try
            {
                return Directory.GetDirectories(directory);
            }
            catch (UnauthorizedAccessException)
            {
                return Array.Empty<string>();
            }
        }

        private static bool IsGameRoot(string directory)
        {
            return _RootMarkers.All(marker => Resolve(directory, marker) != null);
        }

        /// <summary>
        /// Copies the files from the game folder into Assets/{targetFolder}. Returns the ones that could not be found.
        /// </summary>
        public static List<string> CopyInto(string gameRoot, string targetFolder, IEnumerable<string> relativePaths)
        {
            var missing = new List<string>();

            foreach (string relative in relativePaths)
            {
                string source = Resolve(gameRoot, relative);
                if (source == null || !File.Exists(source))
                {
                    missing.Add(relative);
                    continue;
                }

                string target = Path.Combine("Assets", targetFolder, relative);
                Directory.CreateDirectory(Path.GetDirectoryName(target));
                File.Copy(source, target, true);
            }

            return missing;
        }

        /// <summary>
        /// Finds a path below a folder without caring about upper or lower case.
        /// </summary>
        public static string Resolve(string root, string relative)
        {
            string current = root;
            foreach (string part in relative.Split('/', '\\'))
            {
                string direct = Path.Combine(current, part);
                if (File.Exists(direct) || Directory.Exists(direct))
                {
                    current = direct;
                    continue;
                }

                string match = Directory.Exists(current)
                    ? Directory.EnumerateFileSystemEntries(current)
                        .FirstOrDefault(entry => Path.GetFileName(entry).Equals(part, StringComparison.OrdinalIgnoreCase))
                    : null;
                if (match == null)
                {
                    return null;
                }

                current = match;
            }

            return current;
        }
    }
}
