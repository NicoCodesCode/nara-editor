namespace NaraEditor.Core;

public static class WordCounter
{
    public static int Count(string text)
    {
        return text.Split(null as char[], StringSplitOptions.RemoveEmptyEntries).Length;
    }
}