namespace NaraEditor.Core.Tests;

public class RhymeIndexTests
{
    [Fact]
    public void GetRhymes_Cat_ContainsHat()
    {
        Assert.Contains("hat", RhymeIndex.GetRhymes("cat"));
    }

    [Fact]
    public void GetRhymes_Cat_DoesNotContainCat()
    {
        Assert.DoesNotContain("cat", RhymeIndex.GetRhymes("cat"));
    }

    [Fact]
    public void GetRhymes_UpperCaseCat_DoesNotContainCat()
    {
        Assert.DoesNotContain("cat", RhymeIndex.GetRhymes("Cat"));
    }

    [Fact]
    public void GetRhymes_UnknownWord_ReturnsEmpty()
    {
        Assert.Empty(RhymeIndex.GetRhymes("asdf"));
    }

    [Fact]
    public void GetRhymes_Read_ContainsNoVariantEntries()
    {
        Assert.DoesNotContain("(", RhymeIndex.GetRhymes("read"));
    }

    [Fact]
    public void GetRhymes_Read_ContainsNoDuplicates()
    {
        IReadOnlyList<string> rhymes = RhymeIndex.GetRhymes("read");
        Assert.Equal(rhymes.Count, rhymes.Distinct().Count());
    }

    [Fact]
    public void GetRhymes_Read_ContainsRedAndReed()
    {
        IReadOnlyList<string> rhymes = RhymeIndex.GetRhymes("read");
        Assert.Contains("red", rhymes);
        Assert.Contains("reed", rhymes);
    }

    [Fact]
    public void GetRhymes_Cat_ReturnsSortedWords()
    {
        IReadOnlyList<string> rhymes = RhymeIndex.GetRhymes("cat");
        Assert.Equal(rhymes, [.. rhymes.Order(StringComparer.Ordinal)]);
    }
}