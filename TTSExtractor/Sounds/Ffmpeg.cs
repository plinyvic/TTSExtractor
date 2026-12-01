using System.Diagnostics;

namespace TTSExtractor.Sounds
{
    /// <summary>
    /// Compressed audio encoding is handed off to ffmpeg, which must be on the PATH.
    /// </summary>
    public static class Ffmpeg
    {
        /// <summary>
        /// Writes a wav file to the path, encoding it first if the extension asks for another format.
        /// </summary>
        public static void SaveWav(byte[] wavBytes, string path)
        {
            if (Path.GetExtension(path).Equals(".wav", StringComparison.OrdinalIgnoreCase))
            {
                File.WriteAllBytes(path, wavBytes);
                return;
            }

            // ffmpeg picks the codec from the extension
            var startInfo = new ProcessStartInfo("ffmpeg") { RedirectStandardInput = true };
            foreach (string argument in new[] { "-y", "-loglevel", "error", "-i", "pipe:0", "-q:a", "2", path })
            {
                startInfo.ArgumentList.Add(argument);
            }

            using Process ffmpeg = Process.Start(startInfo);
            ffmpeg.StandardInput.BaseStream.Write(wavBytes);
            ffmpeg.StandardInput.Close();
            ffmpeg.WaitForExit();

            if (ffmpeg.ExitCode != 0)
            {
                throw new ApplicationException($"ffmpeg failed to encode {path}");
            }
        }
    }
}
