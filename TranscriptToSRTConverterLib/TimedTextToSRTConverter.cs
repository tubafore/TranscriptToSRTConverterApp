using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TranscriptToSRTConverterLib.Models.TimedText;

namespace TranscriptToSRTConverterLib;

public static class TimedTextToSRTConverter
{
    public static void Convert(string sourceJsonFile, string destinationSRTFile)
    {
        YoutubeTimedText input = YoutubeTimedTextReader.ReadYoutubeTimedTextFile(sourceJsonFile);
        List<SRTLine> lines = [];

        int lineNumber = 1;
        foreach (Event textEvent in input.Events.OrderBy(t => t.TStartMs))
        {
            SRTLine line = SRTLine.FromEvent(textEvent);
            line.LineNumber = lineNumber++;
            lines.Add(SRTLine.FromEvent(textEvent));
        }

        StringBuilder sb = new();
        foreach (SRTLine line in lines)
        {
            sb.AppendLine(line.ToString());
            sb.AppendLine();
        }
        File.WriteAllText(destinationSRTFile, sb.ToString());
    }
}
