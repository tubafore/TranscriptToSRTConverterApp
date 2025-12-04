using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TranscriptToSRTConverterLib;

public static class FileNameCleaner
{
    public static string SanitizeFileName(string fileName)
    {
        string result = fileName.Replace("*", "");
        result = result.Replace("?", "");
        result = result.Replace("\"", "");
        result = result.Replace("<", "");
        result = result.Replace(">", "");
        result = result.Replace("|", "");
        return result;
    }
}
