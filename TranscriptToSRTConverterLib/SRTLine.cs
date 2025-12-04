using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TranscriptToSRTConverterLib.Models.TimedText;

namespace TranscriptToSRTConverterLib;

public class SRTLine
{
    public int LineNumber { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public string Text { get; set; } = string.Empty;

    public override string ToString()
    {
        return $"""
            {LineNumber}
            {StartTime.ToString(Constants.SRTTimeFormat)} --> {EndTime.ToString(Constants.SRTTimeFormat)}
            {Text}
            """;
    }

    public static SRTLine FromEvent(Event e)
    {
        SRTLine line = new()
        {
            StartTime = TimeSpan.FromMilliseconds(e.TStartMs),
            EndTime = TimeSpan.FromMilliseconds(e.TStartMs + e.DDurationMs),
            Text = string.Join('\n', e.Segs.Select(t => t.Utf8))
        };
        return line;
    }
}
