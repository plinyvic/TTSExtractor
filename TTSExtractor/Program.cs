using TTSExtractor.Cli;
using TTSExtractor.InputData;
using TTSExtractor.Resource;

namespace TTSExtractor
{
    internal class Program
    {
#if DEBUG
        private const string Usage = @"Usage: TTSExtractor [options]

Asks for your game folders, copies the game files it needs, extracts the assets and installs them into UFO TTS.
Anything not given as an option is prompted for.

  --ufo <folder>    your UFO: Enemy Unknown / UFO Defense folder
  --tftd <folder>   your Terror from the Deep folder
  --tts <folder>    your UFO: The Two Sides folder
  --extract-only    only run the extraction on the files already in Assets, writing to Output
  --help            show this text";
#endif

        static int Main(string[] args)
        {
            string ufo = null;
            string tftd = null;
            string tts = null;
            bool extractOnly = false;

            // command line args are a development aid, so release builds ignore them and just prompt
#if DEBUG
            for (int i = 0; i < args.Length; i++)
            {
                switch (args[i].ToLowerInvariant())
                {
                    case "--ufo" when i + 1 < args.Length:
                        ufo = args[++i];
                        break;
                    case "--tftd" when i + 1 < args.Length:
                        tftd = args[++i];
                        break;
                    case "--tts" when i + 1 < args.Length:
                        tts = args[++i];
                        break;
                    case "--extract-only":
                        extractOnly = true;
                        break;
                    case "--help":
                    case "-h":
                    case "/?":
                        Console.WriteLine(Usage);
                        return 0;
                    default:
                        Console.WriteLine($"Unknown or incomplete arg '{args[i]}'.");
                        Console.WriteLine(Usage);
                        return 2;
                }
            }
#endif

            int result = Run(ufo, tftd, tts, extractOnly);
            if (!extractOnly)
            {
                WaitForEnter();
            }

            return result;
        }

        private static int Run(string ufo, string tftd, string tts, bool extractOnly)
        {
            try
            {
                if (!MoveToProjectFolder())
                {
                    Console.WriteLine("Could not find the Config and Palettes folders. Run the program from its own folder.");
                    return 1;
                }

                if (extractOnly)
                {
                    ResourceManager resourceManager = new ResourceManager();
                    InputReader.ParseInputs(resourceManager);
                    resourceManager.SaveAllOutputs();
                    return 0;
                }

                return new SetupCli(ufo, tftd, tts).Run();
            }
            // anything unexpected is reported here, so that the window stays open long enough to read it
            catch (Exception exception)
            {
                Console.WriteLine($"Stopped: {exception.Message}");
                return 1;
            }
        }

        /// <summary>
        /// Keeps the window open when the program was started by double clicking it.
        /// </summary>
        private static void WaitForEnter()
        {
            if (!Console.IsInputRedirected)
            {
                Console.WriteLine();
                Console.Write("Press Enter to close.");
                Console.ReadLine();
            }
        }

        /// <summary>
        /// The configs and assets are found relative to the working directory, so go to the folder that holds them.
        /// </summary>
        private static bool MoveToProjectFolder()
        {
            foreach (string start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
            {
                DirectoryInfo directory = new DirectoryInfo(start);
                for (int level = 0; directory != null && level < 6; level++, directory = directory.Parent)
                {
                    if (Directory.Exists(Path.Combine(directory.FullName, "Config")) && Directory.Exists(Path.Combine(directory.FullName, "Palettes")))
                    {
                        Directory.SetCurrentDirectory(directory.FullName);
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
