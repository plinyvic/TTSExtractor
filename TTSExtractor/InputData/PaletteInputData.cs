using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTSExtractor.InputData
{
    public class PaletteInputData
    {
        public string SourceFile { get; }
        public string Name { get; }

        /// <summary>
        /// Load every entry as an opaque color, including entry 0, instead of treating entry 0 as transparent.
        /// </summary>
        public bool Opaque { get; set; }

        [JsonConstructor]
        public PaletteInputData(string sourceFile, string name)
        {
            SourceFile = sourceFile;
            Name = name;
        }
    }
}
