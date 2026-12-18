using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.Storage.Pickers;
using Windows.Storage.Streams;
using Windows.UI.Popups;

namespace SampleBrowser.Maui.DocIO.Services
{
    public partial class SaveService
    {
        public async partial void SaveAndView(string filename, string contentType, MemoryStream stream)
        {
            StorageFile stFile;
            string extension = Path.GetExtension(filename);
            //Gets process windows handle to open the dialog in application process. 
            IntPtr windowHandle = System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle;
            if (!Windows.Foundation.Metadata.ApiInformation.IsTypePresent("Windows.Phone.UI.Input.HardwareButtons"))
            {
                //Creates file save picker to save a file. 
                FileSavePicker savePicker = new();
                if (extension == ".xlsx")
                {
                    savePicker.DefaultFileExtension = ".xlsx";
                    savePicker.SuggestedFileName = filename;
                    //Saves the file as xlsx file.
                    savePicker.FileTypeChoices.Add("XLSX", new List<string>() { ".xlsx" });
                }
                if (extension == ".docx")
                {
                    savePicker.DefaultFileExtension = ".docx";
                    savePicker.SuggestedFileName = filename;
                    //Saves the file as Docx file.
                    savePicker.FileTypeChoices.Add("DOCX", new List<string>() { ".docx" });
                }
                else if (extension == ".doc")
                {
                    savePicker.DefaultFileExtension = ".doc";
                    savePicker.SuggestedFileName = filename;
                    //Saves the file as Doc file.
                    savePicker.FileTypeChoices.Add("DOC", new List<string>() { ".doc" });
                }
                else if (extension == ".md")
                {
                    savePicker.DefaultFileExtension = ".md";
                    savePicker.SuggestedFileName = filename;
                    //Saves the file as markdown file.
                    savePicker.FileTypeChoices.Add("Markdown", new List<string>() { ".md" });
                }
                else if (extension == ".rtf")
                {
                    savePicker.DefaultFileExtension = ".rtf";
                    savePicker.SuggestedFileName = filename;
                    //Saves the file as Rtf file.
                    savePicker.FileTypeChoices.Add("RTF", new List<string>() { ".rtf" });
                }
                else if (extension == ".pdf")
                {
                    savePicker.DefaultFileExtension = ".pdf";
                    savePicker.SuggestedFileName = filename;
                    //Saves the file as Pdf file.
                    savePicker.FileTypeChoices.Add("PDF", new List<string>() { ".pdf" });
                }
                else if (extension == ".pptx")
                {
                    savePicker.DefaultFileExtension = ".pptx";
                    savePicker.SuggestedFileName = filename;
                    //Saves the file as pptx file.
                    savePicker.FileTypeChoices.Add("PPTX", new List<string>() { ".pptx" });
                }
                else if (extension == ".png")
                {
                    savePicker.DefaultFileExtension = ".png";
                    savePicker.SuggestedFileName = filename;
                    //Saves the file as png file.
                    savePicker.FileTypeChoices.Add("PNG", new List<string>() { ".png" });
                }
                else if (extension == ".html")
                {
                    savePicker.DefaultFileExtension = ".html";
                    savePicker.SuggestedFileName = filename;
                    //Saves the file as png file.
                    savePicker.FileTypeChoices.Add("HTML", new List<string>() { ".html" });
                }
                else if (extension == ".mhtml")
                {
                    savePicker.DefaultFileExtension = ".mhtml";
                    savePicker.SuggestedFileName = filename;
                    //Saves the file as mhtml file.
                    savePicker.FileTypeChoices.Add("MHTML", new List<string>() { ".mhtml" });
                }
                else if (extension == ".epub")
                {
                    savePicker.DefaultFileExtension = ".epub";
                    savePicker.SuggestedFileName = filename;
                    //Saves the file as epub file.
                    savePicker.FileTypeChoices.Add("EPUB", new List<string>() { ".epub" });
                }
                else if (extension == ".odt")
                {
                    savePicker.DefaultFileExtension = ".odt";
                    savePicker.SuggestedFileName = filename;
                    //Saves the file as epub file.
                    savePicker.FileTypeChoices.Add("ODT", new List<string>() { ".odt" });
                }

                WinRT.Interop.InitializeWithWindow.Initialize(savePicker, windowHandle);
                stFile = await savePicker.PickSaveFileAsync();
            }
            else
            {
                StorageFolder local = ApplicationData.Current.LocalFolder;
                stFile = await local.CreateFileAsync(filename, CreationCollisionOption.ReplaceExisting);
            }
            if (stFile != null)
            {
                using (IRandomAccessStream zipStream = await stFile.OpenAsync(FileAccessMode.ReadWrite))
                {
                    //Writes compressed data from memory to file.
                    using Stream outstream = zipStream.AsStreamForWrite();
                    outstream.SetLength(0);
                    //Saves the stream as file.
                    byte[] buffer = stream.ToArray();
                    outstream.Write(buffer, 0, buffer.Length);
                    outstream.Flush();
                }
                //Create message dialog box. 
                MessageDialog msgDialog = new("Do you want to view the document?", "File has been created successfully");
                UICommand yesCmd = new("Yes");
                msgDialog.Commands.Add(yesCmd);
                UICommand noCmd = new("No");
                msgDialog.Commands.Add(noCmd);

                WinRT.Interop.InitializeWithWindow.Initialize(msgDialog, windowHandle);

                //Showing a dialog box. 
                IUICommand cmd = await msgDialog.ShowAsync();
                if (cmd.Label == yesCmd.Label)
                {
                    //Launch the saved file. 
                    await Windows.System.Launcher.LaunchFileAsync(stFile);
                }
            }
        }
    }
}
