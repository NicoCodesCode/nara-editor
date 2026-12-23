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
    
    [RelayCommand]
    private async Task OpenFile()
    {
        string? path = await fileDialogService.OpenFileAsync();
        if (path != null)
        {
            string content = await File.ReadAllTextAsync(path);
            FileContent = new TextDocument(content);
        }
    }
}