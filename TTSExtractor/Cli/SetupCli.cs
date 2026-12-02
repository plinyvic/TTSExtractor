using TTSExtractor.InputData;
using TTSExtractor.Resource;

namespace TTSExtractor.Cli
{
    /// <summary>
    /// Asks for the game folders, copies the needed game files, runs the extraction and installs the result into TTS.
    /// </summary>
    public class SetupCli
    {
        private string _ufoFolder;
        private string _tftdFolder;
        private string _ttsFolder;

        public SetupCli(string ufoFolder, string tftdFolder, string ttsFolder)
        {
            _ufoFolder = ufoFolder;
            _tftdFolder = tftdFolder;
            _ttsFolder = ttsFolder;
        }

        public int Run()
        {
            Console.WriteLine("TTSExtractor: turns your copies of UFO Defense and Terror from the Deep into assets for UFO: The Two Sides.");
            Console.WriteLine();

            Dictionary<string, SortedSet<string>> needed = GameFiles.ReferencedFiles(InputReader._INPUTDIRECTORY);

            if (!PrepareGame("UFO Defense", ref _ufoFolder, GameFiles.UfoFolder, needed[GameFiles.UfoFolder])
                || !PrepareGame("Terror from the Deep", ref _tftdFolder, GameFiles.TftdFolder, needed[GameFiles.TftdFolder]))
            {
                return 1;
            }

            if (!AskForTtsFolder())
            {
                return 1;
            }

            Console.WriteLine();
            Console.WriteLine("Extracting...");
            ResourceManager resourceManager = new ResourceManager();
            InputReader.ParseInputs(resourceManager);
            resourceManager.SaveAllOutputs();

            return Install();
        }

        private bool PrepareGame(string title, ref string folder, string assetsFolder, SortedSet<string> files)
        {
            while (true)
            {
                string answer = folder ?? Ask($"Folder of your {title} game");
                if (answer == null)
                {
                    return false;
                }

                string root = GameFiles.FindGameRoot(answer);

                if (root == null)
                {
                    Console.WriteLine($"  Could not find the {title} files in '{answer}'. The folder should hold GEOGRAPH and UFOGRAPH.");
                }
                else
                {
                    List<string> missing = GameFiles.CopyInto(root, assetsFolder, files);
                    if (missing.Count == 0)
                    {
                        Console.WriteLine($"  Copied {files.Count} {title} files from {root}");
                        return true;
                    }

                    Console.WriteLine($"  {missing.Count} of {files.Count} {title} files are missing in {root}, for example:");
                    foreach (string file in missing.Take(8))
                    {
                        Console.WriteLine($"    {file}");
                    }
                }

                if (folder != null)
                {
                    return false;
                }
            }
        }

        private bool AskForTtsFolder()
        {
            while (true)
            {
                string answer = _ttsFolder ?? Ask("Folder of UFO: The Two Sides (where Ufo.exe is)");
                if (answer == null)
                {
                    return false;
                }

                if (TtsInstall.LooksLikeTts(answer))
                {
                    _ttsFolder = Path.GetFullPath(answer);
                    return true;
                }

                Console.WriteLine($"  '{answer}' does not look like a UFO: The Two Sides folder (no Ufo.exe or graphics_new).");
                if (_ttsFolder != null)
                {
                    return false;
                }
            }
        }

        private int Install()
        {
            List<string> files = TtsInstall.OutputFiles();
            var (added, replaced, identical) = TtsInstall.Compare(_ttsFolder, files);

            Console.WriteLine();
            Console.WriteLine($"Copying {files.Count} files to {_ttsFolder}:");
            Console.WriteLine($"  {added.Count} new, {replaced.Count} replacing a different file, {identical.Count} already identical.");

            TtsInstall.Copy(_ttsFolder, added.Concat(replaced));
            TtsInstall.DisableMidi(_ttsFolder);
            Console.WriteLine($"Copied {added.Count + replaced.Count} files.");
            Console.WriteLine("Done.");
            return 0;
        }

        /// <summary>
        /// Prompts for a line. Returns null if there is no one to ask.
        /// </summary>
        private static string Ask(string question)
        {
            if (Console.IsInputRedirected)
            {
                Console.WriteLine($"{question}: no value was given and input is not interactive.");
                return null;
            }

            Console.Write($"{question}: ");
            string answer = Console.ReadLine()?.Trim().Trim('"');
            return string.IsNullOrEmpty(answer) ? null : answer;
        }

    }
}
