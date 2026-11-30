using System;

namespace TTSExtractor.ImageExtractors
{
    /// <summary>
    /// TFTD .BDY run length encoded images.
    /// </summary>
    public class BdyExtractor : IImageExtractor
    {
        /// <summary>
        /// control bytes at or above this repeat the next byte (257 - control) times,
        /// anything lower copies the next (control + 1) bytes.
        /// </summary>
        const byte _REPEAT = 129;

        public byte[] DecodeBytes(in ReadOnlySpan<byte> inputStream, int width = 320, int height = 200)
        {
            byte[] byteStream = new byte[width * height];
            int byteCount = 0;
            int index = 0;

            while (index < inputStream.Length && byteCount < byteStream.Length)
            {
                byte control = inputStream[index++];
                if (control >= _REPEAT)
                {
                    int count = Math.Min(257 - control, byteStream.Length - byteCount);
                    byteStream.AsSpan(byteCount, count).Fill(inputStream[index++]);
                    byteCount += count;
                }
                else
                {
                    int count = Math.Min(control + 1, byteStream.Length - byteCount);
                    inputStream.Slice(index, count).CopyTo(byteStream.AsSpan(byteCount));
                    index += count;
                    byteCount += count;
                }
            }

            return byteStream;
        }
    }
}
