using NAudio.Lame;
using NAudio.Wave;

namespace TTSExtractor.Sounds
{
    public static class AudioFile
    {
        /// <summary>
        /// Writes an 8 bit wav to the path, encoding it first if the extension is .mp3.
        /// </summary>
        public static void Save(byte[] wavBytes, string path)
        {
            string extension = Path.GetExtension(path).ToLowerInvariant();

            if (extension == ".wav")
            {
                File.WriteAllBytes(path, wavBytes);
                return;
            }

            if (extension != ".mp3")
            {
                throw new ArgumentException($"Sounds can only be saved as .wav or .mp3, not {path}");
            }

            using WaveFileReader reader = new WaveFileReader(new MemoryStream(wavBytes));

            byte[] samples = new byte[reader.Length];
            reader.ReadExactly(samples);

            // the encoder wants 16 bit samples, which are signed where 8 bit ones are not
            byte[] wideSamples = new byte[samples.Length * 2];
            for (int i = 0; i < samples.Length; i++)
            {
                wideSamples[i * 2 + 1] = (byte)(samples[i] - 128);
            }

            WaveFormat format = new WaveFormat(reader.WaveFormat.SampleRate, 16, reader.WaveFormat.Channels);
            using LameMP3FileWriter writer = new LameMP3FileWriter(path, format, LAMEPreset.V2);
            writer.Write(wideSamples, 0, wideSamples.Length);
        }
    }
}
