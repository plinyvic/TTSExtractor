using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTSExtractor.InputData
{
    [JsonObject(MemberSerialization = MemberSerialization.OptOut)]
    public class ExtractedSpriteInputData : SpriteInputData
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public string PaletteName { get; set; }

        /// <summary>
        /// .scr/.dat only: palette that supplies the colors for the pixel index range [OverlayStart, OverlayStart + OverlayLength).
        /// Used for backgrounds that are recolored by loading a block of BACKPALS over indices 224-239.
        /// </summary>
        public string OverlayPaletteName { get; set; }

        /// <summary>First pixel index replaced by the overlay palette.</summary>
        public int OverlayStart { get; set; } = 224;

        /// <summary>Index in the overlay palette that OverlayStart maps to (block * 16 for BACKPALS).</summary>
        public int OverlayOffset { get; set; }

        public int OverlayLength { get; set; } = 16;

        /// <summary>.scr/.dat only: force every pixel opaque.</summary>
        public bool Opaque { get; set; }
    }
}
