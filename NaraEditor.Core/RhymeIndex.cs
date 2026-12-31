namespace NaraEditor.Core;

public static class RhymeIndex
{
    private static readonly Dictionary<string, HashSet<string>> Index = new();

    static RhymeIndex()
    {
        foreach (string word in CmuDictionary.CmuDict.Keys)
        {
            if (!RhymeAnalyzer.TryGetRhymingPart(word, out string? rhymingPart)) continue;
            
            if (!Index.TryGetValue(rhymingPart, out HashSet<string>? words))
            {
                words = [];
                Index[rhymingPart] = words;
            }
            
            words.Add(word.Contains('(') ? word[..word.LastIndexOf('(')] : word);
        }
    }

    public static IReadOnlyList<string> GetRhymes(string word)
    {
        var allWords = new HashSet<string>();
        word = word.ToLowerInvariant();
        
        IReadOnlyList<string> rhymingParts = RhymeAnalyzer.GetAllRhymingParts(word);
        foreach (string rhymingPart in rhymingParts)
        {
            if (!Index.TryGetValue(rhymingPart, out HashSet<string>? words)) continue;
            allWords.UnionWith(words.Where(w => w != word));
        }

        return [.. allWords.Order(StringComparer.Ordinal)];
    }
}