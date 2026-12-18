using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using SampleBrowser.Maui.Base;
#if DOCIOSB
using SampleBrowser.Maui.DocIO.Services;
#else
using SampleBrowser.Maui.Services;
#endif
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;

namespace SampleBrowser.Maui.DocIO.DocIO
{
    /// <summary>
    /// Integration logic for xaml.
    /// </summary>
    public partial class HTMLToWord : SampleView
    {
        #region Fields
        private const string DefaultFileName = "HTMLToWord.html";
        private static readonly string[] HtmlExtensions = { ".html", ".htm" };
        private static readonly string[] MhtmlExtensions = { ".mhtml", ".mht" };
        private readonly Assembly assembly;
        private FileResult? selectedFile;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes component.
        /// </summary>
        public HTMLToWord()
        {
            InitializeComponent();
            assembly = typeof(HTMLToWord).GetTypeInfo().Assembly;
#if ANDROID || IOS
            stkLayout.HorizontalOptions = LayoutOptions.Center;
            btnViewTemplate.HorizontalOptions = LayoutOptions.Center;
            btnGenerateDocument.HorizontalOptions = LayoutOptions.Center;
#endif
        }
        #endregion

        #region Events
        /// <summary>
        /// Lets the user choose an HTML or MHTML file to convert.
        /// </summary>
        private async void ButtonChoose_Click(object? sender, EventArgs e)
        {
            PickOptions options = new()
            {
                PickerTitle = "Choose HTML or MHTML file",
                FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.WinUI, new[] { ".html", ".htm", ".mhtml", ".mht" } },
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
        /// Converts the HTML or MHTML file to Word document.
        /// </summary>
        private async void Button_Click(object? sender, EventArgs e)
        {
            string fileName = DefaultFileName;
            if (selectedFile != null)
            {
                fileName = selectedFile.FileName;
                //Checks the extension of the chosen file.
                string chosenExtension = Path.GetExtension(fileName);
                if (!IsExtensionIn(HtmlExtensions, chosenExtension) && !IsExtensionIn(MhtmlExtensions, chosenExtension))
                {
                    await ShowMessageAsync("Please choose HTML or MHTML format document to convert to Word");
                    return;
                }
            }
            try
            {
                using MemoryStream inputStream = await GetInputStreamAsync();
                //Creates a new Word document instance.
                using WordDocument document = new();
                //Opens an existing MHTML file with the MHTML format type, and any other file as HTML.
                FormatType formatType = IsExtensionIn(MhtmlExtensions, Path.GetExtension(fileName)) ? FormatType.Mhtml : FormatType.Html;
                document.Open(inputStream, formatType);

                #region Document SaveOption
                using MemoryStream ms = new();
                //Saves the Word document to the memory stream.
                document.Save(ms, FormatType.Docx);
                ms.Position = 0;
                //Saves the memory stream as file.
                SaveService saveService = new();
                saveService.SaveAndView(Path.GetFileNameWithoutExtension(fileName) + ".docx", "application/msword", ms);
                #endregion Document SaveOption
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                await ShowMessageAsync("The input document could not be processed. Please email support@syncfusion.com for assistance.");
            }
        }

        /// <summary>
        /// Opens the input template HTML file.
        /// </summary>
        private async void ButtonView_Click(object? sender, EventArgs e)
        {
            using MemoryStream ms = await GetInputStreamAsync();
            //Saves the memory stream as file.
            SaveService saveService = new();
            string contentType = selectedFile != null && IsExtensionIn(MhtmlExtensions, Path.GetExtension(selectedFile.FileName)) ? "multipart/related" : "application/html";
            saveService.SaveAndView(selectedFile?.FileName ?? DefaultFileName, contentType, ms);
        }
        #endregion

        #region Helper methods
        /// <summary>
        /// Gets the chosen file, or the default input file when no file is chosen.
        /// </summary>
        private async Task<MemoryStream> GetInputStreamAsync()
        {
            MemoryStream ms = new();
            if (selectedFile != null)
            {
                using Stream stream = await selectedFile.OpenReadAsync();
                await stream.CopyToAsync(ms);
            }
            else
            {
                //Gets the input HTML file.
                string resourcePath = "SampleBrowser.Maui.Resources.DocIO.HTMLToWord.html";
                if (BaseConfig.IsIndividualSB)
                    resourcePath = "SampleBrowser.Maui.DocIO.Resources.DocIO.HTMLToWord.html";
                using Stream? fileStream = assembly.GetManifestResourceStream(resourcePath);
                fileStream?.CopyTo(ms);
            }
            ms.Position = 0;
            return ms;
        }

        private static bool IsExtensionIn(string[] extensions, string extension)
        {
            return Array.FindIndex(extensions, x => string.Equals(x, extension, StringComparison.OrdinalIgnoreCase)) >= 0;
        }

        private async Task ShowMessageAsync(string message)
        {
            Page? page = Window?.Page;
            if (page != null)
                await page.DisplayAlertAsync("Alert", message, "OK");
        }
        #endregion
    }
}
