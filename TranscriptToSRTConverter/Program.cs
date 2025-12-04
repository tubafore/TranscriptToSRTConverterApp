using Spectre.Console;
using TranscriptToSRTConverterLib;
using TranscriptToSRTConverterLib.Models.TimedText;

/// <summary>
/// Where to get the json for this:
/// 
/// 1. Open the youtube video whose subtitles you want to have
/// 2. click "...more" in the description
/// 3. scroll down to the bottom and select show transcript
/// 4. open the Network tab of the inspector
/// 5. In the waterfall pane, enter:  timedtext
/// 6. Either 
///   a. open the url* in a new tab (which will save a file called f.txt), or
///   b. click on the timedtext entry and copy the contents of the response tab to its own file
/// 
/// * The url will look like https://www.youtube.com/api/timedtext?v=AVAC6WnBSTY... and be really long
/// Search 
/// </summary>

internal class Program
{
    private static void Main(string[] args)
    {
        string sourceFileName = FileNameCleaner.SanitizeFileName(AnsiConsole.Ask<string>("Please enter the [red]JSON[/] file name: "));
        string destinationFileName = FileNameCleaner.SanitizeFileName(AnsiConsole.Ask<string>("Please enter the destination [red]SRT[/] file name: "));
        TimedTextToSRTConverter.Convert(sourceFileName, destinationFileName);
    }
}