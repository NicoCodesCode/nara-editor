using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace App.Services;

public class FileDialogService(Window target) : IFileDialogService
{
    public async Task<string?> OpenFileAsync()
    {
        IReadOnlyList<IStorageFile> files = await target.StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions()
            {
                Title = "Open Text File",
                AllowMultiple = false,
                FileTypeFilter = [FilePickerFileTypes.TextPlain]
            });

        return files.Count >= 1 ? files[0].TryGetLocalPath() : null;
    }
}