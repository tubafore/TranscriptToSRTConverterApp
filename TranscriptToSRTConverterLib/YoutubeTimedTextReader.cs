using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TranscriptToSRTConverterLib.Models.TimedText;

namespace TranscriptToSRTConverterLib;

public static class YoutubeTimedTextReader
{
    public static YoutubeTimedText ReadYoutubeTimedTextFile(string jsonFile)
    {
        return ReadYoutubeTimedText(File.ReadAllText(jsonFile));
    }

    public static YoutubeTimedText ReadYoutubeTimedText(string json)
    {
        return JsonSerializer.Deserialize<YoutubeTimedText>(json)!;
    }
}
