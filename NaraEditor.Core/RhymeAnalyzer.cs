using System.Diagnostics.CodeAnalysis;

namespace NaraEditor.Core;

public static class RhymeAnalyzer
{
    public static bool TryGetRhymingPart(string word, [NotNullWhen(true)] out string? rhymingPart)
    {
        rhymingPart = null;
        if (!CmuDictionary.TryGetPhonemes(word, out string[]? phonemes)) return false;
        
        int stressedSyllableIndex = Array.FindLastIndex(phonemes, 
            p => p.EndsWith('1') || p.EndsWith('2'));
        if (stressedSyllableIndex == -1) return false;
        
        rhymingPart = string.Join(' ', phonemes.Skip(stressedSyllableIndex));
        return true;
    }

    public static IReadOnlyList<string> GetAllRhymingParts(string word)
    {
        var rhymingParts = new HashSet<string>();

        // stops at the first variant without a stressed vowel,
        // so a few function words lose later variants
        for (var n = 1;; n++)
        {
            string key = n == 1 ? word : $"{word}({n})";
            if (!TryGetRhymingPart(key, out string? rhymingPart)) break;
            rhymingParts.Add(rhymingPart);
        }
        
        return [.. rhymingParts];
    }

    public static bool DoRhyme(string wordA, string wordB)
    {
        if (!TryGetRhymingPart(wordA, out string? rhymingPartA)) return false;
        if (!TryGetRhymingPart(wordB, out string? rhymingPartB)) return false;
        return rhymingPartA == rhymingPartB;
    }
}