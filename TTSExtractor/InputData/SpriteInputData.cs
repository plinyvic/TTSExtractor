using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTSExtractor.InputData
{
    [JsonObject(MemberSerialization = MemberSerialization.OptOut)]
    public class SpriteInputData
    {
        public string SourceFile { get; set; }
        public string Name { get; set; }

        // optional region to cut out of the loaded image, applied before any upscale. set all four or none.
        public int? CropX { get; set; }
        public int? CropY { get; set; }
        public int? CropWidth { get; set; }
        public int? CropHeight { get; set; }

        [JsonProperty(Required = Required.DisallowNull)]
        public int? TargetWidth { get; set; }

        [JsonProperty(Required = Required.DisallowNull)]
        public int? TargetHeight { get; set; }
    }
}
