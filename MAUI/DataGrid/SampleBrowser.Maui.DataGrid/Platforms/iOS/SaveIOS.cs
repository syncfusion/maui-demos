using QuickLook;
using System;
using System.IO;
using System.Threading.Tasks;
using UIKit;

namespace SampleBrowser.Maui.Services
{
    public partial class SaveService
    {
       public partial void SaveAndView(string filename, string contentType, MemoryStream stream)
        {
            string exception = string.Empty;

            string path = Environment.GetFolderPath(Environment.SpecialFolder.Personal);

            // Sanitize and validate file path
            filename = Path.GetFileName(filename);

            string filePath = Path.GetFullPath(Path.Combine(path, filename));

            string rootPath = Path.GetFullPath(path);
            if (!rootPath.EndsWith(Path.DirectorySeparatorChar))
            {
                rootPath += Path.DirectorySeparatorChar;
            }

            if (!filePath.StartsWith(rootPath, StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException("Access denied: Path is outside the allowed directory.");
            }

            try
            {
                stream.Position = 0;

                using (FileStream fileStream = File.Open(filePath, FileMode.Create))
                {
                    stream.CopyTo(fileStream);
                    fileStream.Flush();
                }
            }
            catch (Exception e)
            {
                exception = e.ToString();
            }
            if (contentType != "application/html" || exception == string.Empty)
            {
#pragma warning disable CA1416 //This call site is reachable on: 'iOS' 14.2 and later, 'maccatalyst' 14.2 and later. 'UIApplication.KeyWindow.get' is unsupported on: 'ios' 13.0 and later, 'maccatalyst' 13.0 and later.
#pragma warning disable CA1422 // Validate platform compatibility
                UIViewController? currentController = UIApplication.SharedApplication!.KeyWindow!.RootViewController;
#pragma warning disable CA1422 // Validate platform compatibility
#pragma warning restore CA1416 //This call site is reachable on: 'iOS' 14.2 and later, 'maccatalyst' 14.2 and later. 'UIApplication.KeyWindow.get' is unsupported on: 'ios' 13.0 and later, 'maccatalyst' 13.0 and later.
                while (currentController!.PresentedViewController != null)
                    currentController = currentController.PresentedViewController;

                QLPreviewController qlPreview = new();
                QLPreviewItem item = new QLPreviewItemBundle(filename, filePath);
                qlPreview.DataSource = new PreviewControllerDS(item);
                currentController.PresentViewController((UIViewController)qlPreview, true, null);
            }
        }
    }
}
