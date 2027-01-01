using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;
using App.Services;
using AvaloniaEdit.Document;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NaraEditor.Core;

namespace App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly IFileDialogService _fileDialogService; 
    private string? _currentFilePath;

    [ObservableProperty]
    public partial TextDocument FileContent { get; set; } = new();
    
    [ObservableProperty]
    public partial int WordCount { get; set; } = 0;

    [ObservableProperty]
    public partial string? SearchWord { get; set; } = null;
    
    [ObservableProperty]
    public partial ObservableCollection<string> Rhymes { get; set; } = [];
    
    [ObservableProperty] 
    public partial string? ErrorMessage { get; set; } = null;

    public MainViewModel(IFileDialogService fileDialogService)
    {
        _fileDialogService = fileDialogService;
        FileContent?.TextChanged += OnTextChanged;
    }
    
    [RelayCommand]
    private async Task OpenFile()
    {
        ErrorMessage = null;
        
        string? path = await _fileDialogService.OpenFileAsync();
        try
        {
            if (path != null)
            {
                string content = await File.ReadAllTextAsync(path);
                FileContent = new TextDocument(content);
                _currentFilePath = path;
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            ErrorMessage = $"Could not open file: {e.Message}";
        }
    }

    [RelayCommand]
    private async Task SaveFile()
    {
        ErrorMessage = null;
        
        if (_currentFilePath != null)
            await TryWriteFileToPath(_currentFilePath, FileContent.Text);
        else
            await SaveFileAs();
    }

    [RelayCommand]
    private async Task SaveFileAs()
    {
        ErrorMessage = null;
        
        string? path = await _fileDialogService.SaveFileAsync();
        if (path is null) return;
        
        if (await TryWriteFileToPath(path, FileContent.Text))
        {
            _currentFilePath = path;
        }
    }

    [RelayCommand]
    private void FindRhymes()
    {
        ErrorMessage = null;
        if (SearchWord is null or "") return;
        
        IReadOnlyList<string> rhymes = RhymeIndex.GetRhymes(SearchWord.Trim());
        if (rhymes.Count == 0)
        {
            Rhymes.Clear();
            ErrorMessage = $"No rhymes found for {SearchWord}";
            return;
        }
        
        Rhymes = [.. rhymes];
    }
    
    partial void OnFileContentChanged(TextDocument oldValue, TextDocument newValue)
    {
        oldValue.TextChanged -= OnTextChanged;
        newValue.TextChanged += OnTextChanged;
        OnTextChanged(this, EventArgs.Empty);
    }
    
    private void OnTextChanged(object? sender, EventArgs e)
    {
        WordCount = WordCounter.Count(FileContent.Text);
    }

    private async Task<bool> TryWriteFileToPath(string path, string contents)
    {
        try
        {
            await File.WriteAllTextAsync(path, contents);
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            ErrorMessage = $"Could not save file: {e.Message}";
            return false;
        }
    }
}