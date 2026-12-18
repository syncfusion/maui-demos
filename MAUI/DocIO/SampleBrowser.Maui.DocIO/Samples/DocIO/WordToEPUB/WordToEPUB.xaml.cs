using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
#if DOCIOSB
using SampleBrowser.Maui.DocIO.Services;
#else
using SampleBrowser.Maui.Services;
#endif
using SampleBrowser.Maui.Base;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace SampleBrowser.Maui.DocIO.DocIO
{
    /// <summary>
    /// Integration logic for xaml.
    /// </summary>
    public partial class WordToEPUB : SampleView
    {
        #region Fields
        private static readonly string[] SupportedExtensions = { ".doc", ".docx", ".rtf", ".dot", ".dotm", ".dotx", ".docm", ".xml" };
        private FileResult? selectedFile;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes component.
        /// </summary>
        public WordToEPUB()
        {
            InitializeComponent();
#if ANDROID || IOS
            stkLayout.HorizontalOptions = LayoutOptions.Center;
            btnGenerateDocument.HorizontalOptions = LayoutOptions.Center;
#endif
        }
        #endregion

        #region Events
        /// <summary>
        /// Lets the user choose a Word document to convert.
        /// </summary>
        private async void ButtonChoose_Click(object? sender, EventArgs e)
        {
            PickOptions options = new()
            {
                PickerTitle = "Choose Word document",
                FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.WinUI, SupportedExtensions },
                    { DevicePlatform.Android, new[] { "*/*" } },
                    { DevicePlatform.iOS, new[] { "public.item" } },
                    { DevicePlatform.MacCatalyst, new[] { "public.item" } }
                })
            };
            FileResult? result = await FilePicker.Default.PickAsync(options);
            if (result != null)
            {
                selectedFile = result;
                txtFileName.Text = result.FileName;
            }
        }

        /// <summary>
        /// Converts the Word document to EPUB file.
        /// </summary>
        private async void Button_Click(object? sender, EventArgs e)
        {
            if (selectedFile == null)
            {
                await ShowMessageAsync("Browse a Word document and then click the button to convert as an EPUB document");
                return;
            }
            //Checks the extension of the chosen file.
            string extension = Path.GetExtension(selectedFile.FileName);
            if (Array.FindIndex(SupportedExtensions, x => string.Equals(x, extension, StringComparison.OrdinalIgnoreCase)) < 0)
            {
                await ShowMessageAsync("Please choose Word format document to convert to EPUB");
                return;
            }
            try
            {
                using MemoryStream inputStream = new();
                using (Stream stream = await selectedFile.OpenReadAsync())
                {
                    await stream.CopyToAsync(inputStream);
                }
                inputStream.Position = 0;
                //Loads the Word document.
                using WordDocument document = new(inputStream, FormatType.Automatic);

                #region Document SaveOption
                using MemoryStream ms = new();
                //Saves the Word document as EPUB to the memory stream.
                document.Save(ms, FormatType.EPub);
                ms.Position = 0;
                //Saves the memory stream as file.
                SaveService saveService = new();
                saveService.SaveAndView(Path.GetFileNameWithoutExtension(selectedFile.FileName) + ".epub", "application/epub+zip", ms);
                #endregion Document SaveOption
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                await ShowMessageAsync("The input document could not be processed. Please email support@syncfusion.com for assistance.");
            }
        }
        #endregion

        #region Helper methods
        private async Task ShowMessageAsync(string message)
        {
            Page? page = Window?.Page;
            if (page != null)
                await page.DisplayAlertAsync("Alert", message, "OK");
        }
        #endregion
    }
}
