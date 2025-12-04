using System.Text.Json.Serialization;

namespace TranscriptToSRTConverterLib.Models.TimedText;

public class YoutubeTimedText
{
    [JsonPropertyName("wireMagic")]
    public string WireMagic { get; set; } = string.Empty;
    [JsonPropertyName("pens")]
    public Pen[] Pens { get; set; } = [];
    [JsonPropertyName("wsWinStyles")]
    public WsWinStyle[] WsWinStyles { get; set; } = [];
    [JsonPropertyName("wpWinPositions")]
    public WpWinPosition[] WpWinPositions { get; set; } = [];
    [JsonPropertyName("events")]
    public Event[] Events { get; set; } = [];
}
