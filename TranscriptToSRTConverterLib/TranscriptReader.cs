using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TranscriptToSRTConverterLib.Models.Transcript;

namespace TranscriptToSRTConverterLib;

public class TranscriptReader
{
    public static List<TranscriptLine> ReadTranscriptFile(string transcriptFilePath)
    {
        return ReadTranscript(File.ReadAllLines(transcriptFilePath));
    }

    public static List<TranscriptLine> ReadTranscript(string[] lines)
    {
        List<TranscriptLine> result = [];
        for (int i = 0; i < lines.Length - 1; i += 2)
        {
            result.Add(new()
            {
                StartTime = TimeSpan.Parse(lines[i]),
                Text = lines[i + 1]
            });
        }
        return result;
    }
}
