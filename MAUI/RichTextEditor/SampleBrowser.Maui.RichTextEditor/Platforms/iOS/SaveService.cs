using Foundation;
using Microsoft.Maui.ApplicationModel;
using UIKit;

namespace SampleBrowser.Maui.RichTextEditor.RichTextEditor;

public partial class SaveService
{
    public async partial Task<bool> SaveAsync(string fileName, string contentType, MemoryStream stream)
    {
        // The document picker exports a copy of a file, so the stream is staged in a temporary file first.
        string tempPath = Path.Combine(Path.GetTempPath(), fileName);
        stream.Position = 0;
        using (var file = File.Create(tempPath))
        {
            await stream.CopyToAsync(file);
        }

        var completion = new TaskCompletionSource<bool>();
        MainThread.BeginInvokeOnMainThread(() =>
        {
            var picker = new UIDocumentPickerViewController(new[] { NSUrl.FromFilename(tempPath) }, true);
            picker.DidPickDocumentAtUrls += (_, _) => completion.TrySetResult(true);
            picker.WasCancelled += (_, _) => completion.TrySetResult(false);

            var controller = Platform.GetCurrentUIViewController();
            if (controller == null)
            {
                completion.TrySetResult(false);
                return;
            }

            controller.PresentViewController(picker, true, null);
        });

        bool saved = await completion.Task;
        File.Delete(tempPath);
        return saved;
    }
}
