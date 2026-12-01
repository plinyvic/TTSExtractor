using TTSExtractor.InputData;

namespace TTSExtractor.Resource
{
    /// <summary>
    /// A file that goes to the output unchanged.
    /// </summary>
    public class CopiedFile : IResource
    {
        public string SourceFile { get; }

        public string Name { get; }

        public CopiedFile(FileInputData input)
        {
            SourceFile = input.SourceFile;
            Name = input.Name;
        }

        public void SaveResource(string path)
        {
            File.Copy(SourceFile, path, true);
        }
    }
}
