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
}