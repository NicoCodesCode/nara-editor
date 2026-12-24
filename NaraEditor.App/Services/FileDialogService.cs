using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;

namespace App.Services;

public class FileDialogService(IStorageProvider storageProvider) : IFileDialogService
{
    public async Task<string?> OpenFileAsync()
    {
        IReadOnlyList<IStorageFile> files = await storageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions()
            {
                Title = "Open Text File",
                AllowMultiple = false,
                FileTypeFilter = [FilePickerFileTypes.TextPlain]
            });

        return files.Count >= 1 ? files[0].TryGetLocalPath() : null;
    }

    public async Task<string?> SaveFileAsync()
    {
        var file = await storageProvider.SaveFilePickerAsync(
            new FilePickerSaveOptions()
            {
                Title = "Save Text File",
                DefaultExtension = "txt",
                FileTypeChoices =  [FilePickerFileTypes.TextPlain],
                ShowOverwritePrompt = true
            });

        return file?.TryGetLocalPath();
    }
}