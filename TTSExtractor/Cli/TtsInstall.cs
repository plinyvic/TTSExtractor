using System.Text.RegularExpressions;

namespace TTSExtractor.Cli
{
    /// <summary>
    /// Puts the extracted files into a UFO: The Two Sides folder.
    /// </summary>
    public static class TtsInstall
    {
        public const string OutputDirectory = "Output";

        public static bool LooksLikeTts(string directory)
        {
            return Directory.Exists(directory)
                && (File.Exists(Path.Combine(directory, "Ufo.exe")) || Directory.Exists(Path.Combine(directory, "graphics_new")));
        }

        /// <summary>
        /// The files that would be copied, as paths below the output folder. Folders starting with an underscore are previews and are left out.
        /// </summary>
        public static List<string> OutputFiles()
        {
            if (!Directory.Exists(OutputDirectory))
            {
                return new List<string>();
            }

            return Directory.GetDirectories(OutputDirectory)
                .Where(directory => !Path.GetFileName(directory).StartsWith('_'))
                .SelectMany(directory => Directory.GetFiles(directory, "*", SearchOption.AllDirectories))
                .Select(file => Path.GetRelativePath(OutputDirectory, file))
                .OrderBy(file => file, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        /// <summary>
        /// Splits the files into those that are new to the TTS folder, those that would replace a different file and those already identical.
        /// </summary>
        public static (List<string> New, List<string> Replaced, List<string> Identical) Compare(string ttsDirectory, List<string> files)
        {
            var added = new List<string>();
            var replaced = new List<string>();
            var identical = new List<string>();

            foreach (string file in files)
            {
                string target = Path.Combine(ttsDirectory, file);
                if (!File.Exists(target))
                {
                    added.Add(file);
                }
                else if (SameContent(Path.Combine(OutputDirectory, file), target))
                {
                    identical.Add(file);
                }
                else
                {
                    replaced.Add(file);
                }
            }

            return (added, replaced, identical);
        }

        public static void Copy(string ttsDirectory, IEnumerable<string> files)
        {
            foreach (string file in files)
            {
                string target = Path.Combine(ttsDirectory, file);
                Directory.CreateDirectory(Path.GetDirectoryName(target));
                File.Copy(Path.Combine(OutputDirectory, file), target, true);
            }
        }

        /// <summary>
        /// Sets midi=false in config.cfg. With midi on, the game looks for .mid music and never tries ogg, mp3 or wav.
        /// </summary>
        /// <returns>A description of what was done.</returns>
        public static string DisableMidi(string ttsDirectory)
        {
            string path = Path.Combine(ttsDirectory, "config.cfg");
            if (!File.Exists(path))
            {
                File.WriteAllText(path, "midi=false;" + Environment.NewLine);
                return "created config.cfg with midi=false";
            }

            string text = File.ReadAllText(path);
            var midiLine = new Regex(@"^[ \t]*midi[ \t]*=[^\r\n]*", RegexOptions.IgnoreCase | RegexOptions.Multiline);

            if (midiLine.IsMatch(text))
            {
                string updated = midiLine.Replace(text, "midi=false;", 1);
                if (updated == text)
                {
                    return "config.cfg already had midi=false";
                }

                File.WriteAllText(path, updated);
                return "set midi=false in config.cfg";
            }

            string newline = text.Contains("\r\n") ? "\r\n" : "\n";
            string separator = text.Length == 0 || text.EndsWith('\n') ? "" : newline;
            File.WriteAllText(path, text + separator + "midi=false;" + newline);
            return "added midi=false to config.cfg";
        }

        private static bool SameContent(string first, string second)
        {
            var firstInfo = new FileInfo(first);
            var secondInfo = new FileInfo(second);
            return firstInfo.Length == secondInfo.Length && File.ReadAllBytes(first).AsSpan().SequenceEqual(File.ReadAllBytes(second));
        }
    }
}
