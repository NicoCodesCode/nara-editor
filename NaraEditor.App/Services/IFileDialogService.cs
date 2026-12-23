using System.Threading.Tasks;

namespace App.Services;

public interface IFileDialogService
{
    public Task<string?> OpenFileAsync();
}