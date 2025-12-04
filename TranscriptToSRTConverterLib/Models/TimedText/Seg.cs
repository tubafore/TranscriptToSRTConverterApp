using System.Text.Json.Serialization;

namespace TranscriptToSRTConverterLib.Models.TimedText;

public class Seg
{
    [JsonPropertyName("utf8")]
    public string Utf8 { get; set; } = string.Empty;
}
