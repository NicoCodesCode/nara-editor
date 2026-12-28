namespace NaraEditor.Core.Tests;

public class CmuDictionaryTests
{
    [Fact]
    public void TryGetPhonemes_KnownWord_ReturnsTrue()
    {
        Assert.True(CmuDictionary.TryGetPhonemes("cat", out string[]? phonemes));
        Assert.Equal(["K", "AE1", "T"], phonemes);
    }

    [Fact]
    public void TryGetPhonemes_UnknownWord_ReturnsFalse()
    {
        Assert.False(CmuDictionary.TryGetPhonemes("asdfgh", out string[]? phonemes));
    }

    [Fact]
    public void TryGetPhonemes_UpperCaseWord_FindsWord()
    {
        Assert.True(CmuDictionary.TryGetPhonemes("CAT", out string[]? phonemes));
        Assert.Equal(["K", "AE1", "T"], phonemes);
    }
}