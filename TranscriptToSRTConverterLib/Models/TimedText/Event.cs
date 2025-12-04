using System.Text.Json.Serialization;

namespace TranscriptToSRTConverterLib.Models.TimedText;

public class Event
{
    [JsonPropertyName("tStartMs")]
    public int TStartMs { get; set; }
    [JsonPropertyName("dDurationMs")]
    public int DDurationMs { get; set; }
    [JsonPropertyName("segs")]
    public Seg[] Segs { get; set; } = [];
}
