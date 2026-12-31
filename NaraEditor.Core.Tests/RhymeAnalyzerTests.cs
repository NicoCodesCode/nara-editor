namespace NaraEditor.Core.Tests;

public class RhymeAnalyzerTests
{
    [Fact]
    public void TryGetRhymingPart_Cat_ReturnsAE1T()
    {
        Assert.True(RhymeAnalyzer.TryGetRhymingPart("cat", out string? rhymingPart));
        Assert.Equal("AE1 T", rhymingPart);
    }

    [Fact]
    public void TryGetRhymingPart_CatAndHat_HaveSameRhymingPart()
    {
        Assert.True(RhymeAnalyzer.TryGetRhymingPart("cat", out string? catRhymingPart));
        Assert.True(RhymeAnalyzer.TryGetRhymingPart("hat", out string? hatRhymingPart));
        Assert.Equal(catRhymingPart, hatRhymingPart);
    }

    [Fact]
    public void TryGetRhymingPart_ElevatorAndRadiator_HaveSameRhymingPart()
    {
        Assert.True(RhymeAnalyzer.TryGetRhymingPart("elevator", out string? elevatorRhymingPart));
        Assert.True(RhymeAnalyzer.TryGetRhymingPart("radiator", out string? radiatorRhymingPart));
        Assert.Equal(elevatorRhymingPart, radiatorRhymingPart);
    }

    [Fact]
    public void TryGetRhymingPart_UnknownWord_ReturnsFalse()
    {
        Assert.False(RhymeAnalyzer.TryGetRhymingPart("asdf", out string? rhymingPart));
        Assert.Null(rhymingPart);
    }

    [Fact]
    public void DoRhyme_CatAndHat_ReturnsTrue()
    {
        Assert.True(RhymeAnalyzer.DoRhyme("cat", "hat"));
    }

    [Fact]
    public void DoRhyme_CatAndDog_ReturnsFalse()
    {
        Assert.False(RhymeAnalyzer.DoRhyme("cat", "dog"));
    }

    [Fact]
    public void DoRhyme_SameWord_ReturnsTrue()
    {
        Assert.True(RhymeAnalyzer.DoRhyme("cat", "cat"));
    }

    [Fact]
    public void DoRhyme_DifferentCase_ReturnsTrue()
    {
        Assert.True(RhymeAnalyzer.DoRhyme("Cat", "hat"));
    }

    [Fact]
    public void DoRhyme_UnknownWord_ReturnsFalse()
    {
        Assert.False(RhymeAnalyzer.DoRhyme("cat", "asdf"));
        Assert.False(RhymeAnalyzer.DoRhyme("asdf", "cat"));
    }

    [Fact]
    public void DoRhyme_ElevatorAndRadiator_ReturnsTrue()
    {
        Assert.True(RhymeAnalyzer.DoRhyme("elevator", "radiator"));
    }

    [Fact]
    public void GetAllRhymingParts_Read_ReturnsTwoParts()
    {
        Assert.Equal(2, RhymeAnalyzer.GetAllRhymingParts("read").Count);
    }
}