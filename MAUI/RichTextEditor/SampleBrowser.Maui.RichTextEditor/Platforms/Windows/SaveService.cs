using Windows.Storage;
using Windows.Storage.Pickers;
using Windows.Storage.Streams;

namespace SampleBrowser.Maui.RichTextEditor.RichTextEditor;

public partial class SaveService
{
    public async partial Task<bool> SaveAsync(string fileName, string contentType, MemoryStream stream)
    {
        string extension = Path.GetExtension(fileName);
        IntPtr windowHandle = System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle;

        var savePicker = new FileSavePicker
        {
            SuggestedFileName = Path.GetFileNameWithoutExtension(fileName),
            DefaultFileExtension = extension
        };
        savePicker.FileTypeChoices.Add(extension.TrimStart('.').ToUpperInvariant(), new List<string> { extension });
        WinRT.Interop.InitializeWithWindow.Initialize(savePicker, windowHandle);

        StorageFile? file = await savePicker.PickSaveFileAsync();
        if (file == null)
        {
            return false;
        }

        using IRandomAccessStream fileStream = await file.OpenAsync(FileAccessMode.ReadWrite);
        using Stream output = fileStream.AsStreamForWrite();
        output.SetLength(0);
        stream.Position = 0;
        await stream.CopyToAsync(output);
        await output.FlushAsync();
        return true;
    }
}
