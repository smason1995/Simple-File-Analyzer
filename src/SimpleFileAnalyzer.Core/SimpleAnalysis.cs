using Ude;

namespace SimpleFileAnalyzer.Core;

public class SimpleAnalysis
{
    public static long GetFileSize(string filePath)
    {
        return new FileInfo(filePath).Length;
    }

    public static int GetLineCount(string filePath)
    {
        return File.ReadAllLines(filePath).Length;
    }

    public static string[] GetCharset(string filePath)
    {
        var characterSet = new CharsetDetector();
        using (var fs = File.OpenRead(filePath))
        {
            characterSet.Feed(fs);
            characterSet.DataEnd();
        }

        string encoding = characterSet.Charset;
        string confidence = (characterSet.Confidence * 100).ToString("F2") + "%";
        return new string[] { encoding, confidence };
    }

    public static string[] GetFileHead(string filePath, int numOflines)
    {
        var lines = File.ReadAllLines(filePath);
        return lines.Take(numOflines).ToArray();
    }

    public static string[] GetFileTail(string filePath, int numOflines)
    {
        var lines = File.ReadAllLines(filePath);
        return lines.Skip(Math.Max(0, lines.Length - numOflines)).ToArray();
    }
}