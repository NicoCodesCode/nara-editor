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

    public static bool DoRhyme(string wordA, string wordB)
    {
        if (!TryGetRhymingPart(wordA, out string? rhymingPartA)) return false;
        if (!TryGetRhymingPart(wordB, out string? rhymingPartB)) return false;
        return rhymingPartA == rhymingPartB;
    }
}