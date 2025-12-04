using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TranscriptToSRTConverterLib.Models.Transcript;

public class TranscriptLine
{
    public TimeSpan StartTime { get; set; }
    public string Text { get; set; } = string.Empty;
}
