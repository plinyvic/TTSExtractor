using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TTSExtractor.InputData;
using TTSExtractor.Palletes;

namespace TTSExtractor.ImageExtractors
{
    public class ExtractorManager
    {
        public static Image<Rgba32> ExtractImage(ExtractedSpriteInputData inputData, JascPalette palette, JascPalette overlayPalette = null)
        {
            string extension = Path.GetExtension(inputData.SourceFile).ToLower();

            if(extension == ".pck")
            {
                return PckExtractor.DecodeFromInputData(inputData, palette);
            }
            else if(extension == ".bdy" || extension == ".spk")
            {
                IImageExtractor extractor = extension == ".bdy" ? new BdyExtractor() : new SpkExtractor();
                byte[] pixels = extractor.DecodeBytes(File.ReadAllBytes(inputData.SourceFile), inputData.Width, inputData.Height);
                return Image.LoadPixelData<Rgba32>(pixels.Select(x => palette.Palette[x]).ToArray(), inputData.Width, inputData.Height);
            }
            else if(extension == ".scr" || extension == ".dat")
            {
                // these file types are uncompressed and dont really need a reader
                Rgba32 ToColor(byte index)
                {
                    int overlayIndex = index - inputData.OverlayStart;
                    Rgba32 color = overlayPalette != null && overlayIndex >= 0 && overlayIndex < inputData.OverlayLength
                        ? overlayPalette.Palette[inputData.OverlayOffset + overlayIndex]
                        : palette.Palette[index];

                    if (inputData.Opaque)
                    {
                        color.A = 0xFF;
                    }

                    return color;
                }

                return Image.LoadPixelData<Rgba32>(File.ReadAllBytes(inputData.SourceFile).Select(ToColor).ToArray(), inputData.Width, inputData.Height);
            }
            else
            {
                throw new NotImplementedException($"{extension} is not supported for extraction.");
            }
        }
    }
}
