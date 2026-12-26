namespace NaraEditor.Core.Tests;

public class WordCounterTests
{
    [Fact]
    public void Count_EmptyString_ReturnsZero()
    {
        int words = WordCounter.Count("");
        Assert.Equal(0, words);
    }

    [Fact]
    public void Count_ExtraSpaces_IgnoresThem()
    {
        int words = WordCounter.Count("   ");
        Assert.Equal(0, words);
    }

    [Fact]
    public void Count_Apostrophes_CountsAsOneWord()
    {
        int words = WordCounter.Count("don't");
        Assert.Equal(1, words);
    }

    [Fact]
    public void Count_NewLines_CountsWordsOnEachLine()
    {
        int words = WordCounter.Count("hello\nworld");
        Assert.Equal(2, words);
    }
}