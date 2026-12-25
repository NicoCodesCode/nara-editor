using System;
using System.IO;
using System.Threading.Tasks;
using App.Services;
using AvaloniaEdit.Document;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace App.ViewModels;

public partial class MainViewModel(IFileDialogService fileDialogService) : ViewModelBase
{
    [ObservableProperty]
    public partial TextDocument FileContent { get; set; } = new("Hello, World!");

    [ObservableProperty] 
    public partial string? ErrorMessage { get; set; } = null;

    private string? _currentFilePath;
    
    [RelayCommand]
    private async Task OpenFile()
    {
        ErrorMessage = null;
        
        string? path = await fileDialogService.OpenFileAsync();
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
            await WriteFileToPath(_currentFilePath, FileContent.Text);
        else
            await SaveFileAs();
    }

    [RelayCommand]
    private async Task SaveFileAs()
    {
        ErrorMessage = null;
        
        string? path = await fileDialogService.SaveFileAsync();
        if (path is not null)
        {
            await WriteFileToPath(path, FileContent.Text);
            _currentFilePath = path;
        }
    }

    private async Task WriteFileToPath(string path, string contents)
    {
        try
        {
            await File.WriteAllTextAsync(path, contents);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            ErrorMessage = $"Could not save file: {e.Message}";
        }
    }
}