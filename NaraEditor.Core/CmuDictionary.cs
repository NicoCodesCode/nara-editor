using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace NaraEditor.Core;

public static class CmuDictionary
{
    private const string ResourceName = "NaraEditor.Core.Data.cmudict.dict";
    private static readonly Assembly Assembly = Assembly.GetExecutingAssembly();
    internal static readonly Dictionary<string, string[]> CmuDict = new();

    static CmuDictionary()
    {
        ReadCmuDict();
    }

    private static void ReadCmuDict()
    {
        using var stream = Assembly.GetManifestResourceStream(ResourceName);
        if (stream == null) throw new FileNotFoundException("cmudict.dict file not found.");
        
        using var reader = new StreamReader(stream);
        while (reader.Peek() >= 0)
        {
            string? line = reader.ReadLine();
            if (string.IsNullOrEmpty(line)) continue;
            
            string[] pronunciationEntry = line.Split(' ');
            string word = pronunciationEntry[0];
            string[] phonemes = pronunciationEntry[1..];
            
            CmuDict[word] = phonemes;
        }
    }

    public static bool TryGetPhonemes(string word, [NotNullWhen(true)] out string[]? phonemes)
    {
        return CmuDict.TryGetValue(word.ToLowerInvariant(), out phonemes); 
    }
}