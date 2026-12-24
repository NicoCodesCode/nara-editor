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

    private string? _currentFilePath;
    
    [RelayCommand]
    private async Task OpenFile()
    {
        string? path = await fileDialogService.OpenFileAsync();
        if (path != null)
        {
            string content = await File.ReadAllTextAsync(path);
            FileContent = new TextDocument(content);
            _currentFilePath = path;
        }
    }

    [RelayCommand]
    private async Task SaveFile()
    {
        if (_currentFilePath != null)
            await File.WriteAllTextAsync(_currentFilePath, FileContent.Text);
        else
            await SaveFileAs();
    }

    [RelayCommand]
    private async Task SaveFileAs()
    {
        string? path = await fileDialogService.SaveFileAsync();
        if (path is not null)
        {
            await File.WriteAllTextAsync(path, FileContent.Text);
            _currentFilePath = path;
        }
    }
}