# NaraEditor

[![CI](https://github.com/NicoCodesCode/nara-editor/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/NicoCodesCode/nara-editor/actions/workflows/ci.yml)

A cross-platform desktop text editor made for writing poetry and song lyrics, 
with a built-in rhyme finder that works fully offline.

Built with C#, [Avalonia UI](https://avaloniaui.net/) 
and [AvaloniaEdit](https://github.com/AvaloniaUI/AvaloniaEdit), following the MVVM pattern.

![NaraEditor screenshot](docs/screenshot.png)

## Features

- Plain text editing with line numbers and undo/redo
- Open, Save and Save As for `.txt` files, with error handling for locked or unreadable files
- Status bar with live line and word counts
- **Rhyme finder:** type a word and get its perfect rhymes from the CMU Pronouncing Dictionary
    - Works offline
    - Handles words with several pronunciations (for example, "read" returns rhymes for both "red" and "reed")
    - Results are sorted alphabetically

## How the rhyme engine works

The engine lives in the class library `NaraEditor.Core`. 

1. The [CMU Pronouncing Dictionary](https://github.com/cmusphinx/cmudict) is embedded in the assembly 
    and parsed once at startup. Each word maps to its phonemes, for example `cat` → `K AE1 T`.
2. A word's **rhyming part** is everything from its last stressed vowel to the end (`AE1 T` for "cat").
3. An index groups every dictionary word by its rhyming part, so looking up rhymes is a single dictionary access.
4. Words with several pronunciations contribute the rhyming parts of all of them.

## Project structure

```
NaraEditor.App/          Avalonia UI: views (AXAML), view models, file dialog service
NaraEditor.Core/         Rhyme engine, word counter, embedded CMU dictionary
NaraEditor.Core.Tests/   xUnit tests for the engine
```

The view model talks to the file pickers through an `IFileDialogService` interface, 
so it has no dependency on any window or control.

## Getting started

Requirements: the [.NET SDK](https://dotnet.microsoft.com/download) (version: 10.0).

```bash
git clone https://github.com/NicoCodesCode/NaraEditor.git
cd NaraEditor
dotnet run --project NaraEditor.App
```

Run the tests:

```bash
dotnet test
```

## Limitations and roadmap

This is a finished first version, not a complete product. Things that aren't built yet:

- **Near and slant rhymes.** Only perfect rhymes are returned, 
    so long words like "problem" often have no results.
- **Word frequency sorting.** The dictionary includes rare words and names, so some results are obscure.
- Syllable counting, per-line syllable counts and rhyme scheme detection
- Synonyms
- Using the selected word in the editor as the search term
- Themes and settings
- Languages other than English

## Credits

- [CMU Pronouncing Dictionary](https://github.com/cmusphinx/cmudict), Carnegie Mellon University (BSD-style license; 
    keep its notice with any distribution)
- [Avalonia UI](https://avaloniaui.net/) and [AvaloniaEdit](https://github.com/AvaloniaUI/AvaloniaEdit)
- [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet)

## License

MIT, see [LICENSE](LICENSE).