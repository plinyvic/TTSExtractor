using System.Text;
using TTSExtractor.InputData;
using TTSExtractor.Resource;

namespace TTSExtractor.Sounds
{
    /// <summary>
    /// A sound effect, held as a complete wav file.
    /// </summary>
    public class Sound : IResource
    {
        public string SourceFile { get; }

        public string Name { get; }

        public byte[] WavBytes { get; }

        public Sound(SoundInputData input)
        {
            SourceFile = input.SourceFile;
            Name = input.Name;

            byte[] entry = CatFile.ReadEntry(input.SourceFile, input.Index);

            if (input.RawSigned8)
            {
                // wav stores 8 bit samples unsigned
                WavBytes = BuildWav(entry.Select(x => (byte)(x + 128)).ToArray(), input.SampleRate);
            }
            else if (entry.Length > 44 && Encoding.ASCII.GetString(entry, 0, 4) == "RIFF")
            {
                // some of the original headers have wrong size fields, so write a fresh header
                WavBytes = BuildWav(entry.Skip(44).ToArray(), BitConverter.ToInt32(entry, 24));
            }
            else
            {
                throw new ArgumentException($"Entry {input.Index} of {input.SourceFile} is not a wav file.");
            }
        }

        private static byte[] BuildWav(byte[] samples, int sampleRate)
        {
            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);

            writer.Write(Encoding.ASCII.GetBytes("RIFF"));
            writer.Write(36 + samples.Length);
            writer.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
            writer.Write(16);
            writer.Write((short)1);     // pcm
            writer.Write((short)1);     // mono
            writer.Write(sampleRate);
            writer.Write(sampleRate);   // bytes per second
            writer.Write((short)1);     // block align
            writer.Write((short)8);     // bits per sample
            writer.Write(Encoding.ASCII.GetBytes("data"));
            writer.Write(samples.Length);
            writer.Write(samples);
            writer.Flush();

            return stream.ToArray();
        }

        public void SaveResource(string path)
        {
            AudioFile.Save(WavBytes, path);
        }
    }
}
