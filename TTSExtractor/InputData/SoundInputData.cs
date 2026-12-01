using Newtonsoft.Json;

namespace TTSExtractor.InputData
{
    [JsonObject(MemberSerialization = MemberSerialization.OptOut)]
    public class SoundInputData
    {
        public string SourceFile { get; set; }
        public string Name { get; set; }

        /// <summary>Index of the sample inside the .CAT archive.</summary>
        public int Index { get; set; }

        /// <summary>Samples are headerless signed 8 bit mono (TFTD) instead of wav files (UFO).</summary>
        public bool RawSigned8 { get; set; }

        /// <summary>Sample rate of headerless samples.</summary>
        public int SampleRate { get; set; } = 11025;
    }
}
