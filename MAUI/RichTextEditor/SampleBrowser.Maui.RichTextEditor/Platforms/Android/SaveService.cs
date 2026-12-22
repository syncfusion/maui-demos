using Android.Content;
using Android.OS;
using Android.Provider;

namespace SampleBrowser.Maui.RichTextEditor.RichTextEditor;

public partial class SaveService
{
    public async partial Task<bool> SaveAsync(string fileName, string contentType, MemoryStream stream)
    {
        stream.Position = 0;
        var context = Android.App.Application.Context;

        if (OperatingSystem.IsAndroidVersionAtLeast(29))
        {
            // Public Downloads folder through MediaStore; no storage permission is needed on Android 10+.
            var values = new ContentValues();
            values.Put(MediaStore.IMediaColumns.DisplayName, fileName);
            values.Put(MediaStore.IMediaColumns.MimeType, contentType);
            values.Put(MediaStore.IMediaColumns.RelativePath, Android.OS.Environment.DirectoryDownloads);

            var resolver = context.ContentResolver;
            var uri = resolver?.Insert(MediaStore.Downloads.ExternalContentUri!, values);
            if (resolver == null || uri == null)
            {
                return false;
            }

            using var output = resolver.OpenOutputStream(uri);
            if (output != null)
            {
                await stream.CopyToAsync(output);
                await output.FlushAsync();
            }

            return true;
        }

        // Older Android versions: app-specific downloads folder, which needs no permission.
        var directory = context.GetExternalFilesDir(Android.OS.Environment.DirectoryDownloads)?.AbsolutePath
            ?? context.FilesDir!.AbsolutePath;
        var path = Path.Combine(directory, fileName);
        using var file = File.Create(path);
        await stream.CopyToAsync(file);
        return true;
    }
}
