namespace TTSExtractor.Sounds
{
    /// <summary>
    /// .CAT archive: a table of (offset, size) pairs, then entries made of a name length byte, the name and the data.
    /// </summary>
    public static class CatFile
    {
        public static byte[] ReadEntry(string path, int index)
        {
            byte[] bytes = File.ReadAllBytes(path);

            // the first offset is also the length of the table
            int count = (int)(BitConverter.ToUInt32(bytes, 0) / 8);
            if (index < 0 || index >= count)
            {
                throw new ArgumentException($"{path} has {count} entries, index {index} is out of range.");
            }

            int offset = (int)BitConverter.ToUInt32(bytes, index * 8);
            int size = (int)BitConverter.ToUInt32(bytes, index * 8 + 4);
            int start = offset + 1 + bytes[offset];

            return bytes.AsSpan(start, Math.Min(size, bytes.Length - start)).ToArray();
        }
    }
}
