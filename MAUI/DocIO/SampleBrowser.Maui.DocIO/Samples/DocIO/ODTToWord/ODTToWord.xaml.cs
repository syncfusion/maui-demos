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
    public partial class ODTToWord : SampleView
    {
        #region Fields
        private const string DefaultFileName = "ODTToWord.odt";
        private const string Extension = ".odt";
        private readonly Assembly assembly;
        private FileResult? selectedFile;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes component.
        /// </summary>
        public ODTToWord()
        {
            InitializeComponent();
            assembly = typeof(ODTToWord).GetTypeInfo().Assembly;
#if ANDROID || IOS
            stkLayout.HorizontalOptions = LayoutOptions.Center;
            btnViewTemplate.HorizontalOptions = LayoutOptions.Center;
            btnGenerateDocument.HorizontalOptions = LayoutOptions.Center;
#endif
        }
        #endregion

        #region Events
        /// <summary>
        /// Lets the user choose an ODT document to convert.
        /// </summary>
        private async void ButtonChoose_Click(object? sender, EventArgs e)
        {
            PickOptions options = new()
            {
                PickerTitle = "Choose ODT document",
                FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.WinUI, new[] { Extension } },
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
        /// Converts the ODT document to Word document.
        /// </summary>
        private async void Button_Click(object? sender, EventArgs e)
        {
            string fileName = DefaultFileName;
            if (selectedFile != null)
            {
                fileName = selectedFile.FileName;
                //Checks the extension of the chosen file.
                if (!string.Equals(Path.GetExtension(fileName), Extension, StringComparison.OrdinalIgnoreCase))
                {
                    await ShowMessageAsync("Please choose ODT format document to convert to Word");
                    return;
                }
            }
            try
            {
                using MemoryStream inputStream = await GetInputStreamAsync();
                //Opens the ODT document.
                using WordDocument document = new(inputStream, FormatType.Odt);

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
        /// Opens the input template ODT document.
        /// </summary>
        private async void ButtonView_Click(object? sender, EventArgs e)
        {
            using MemoryStream ms = await GetInputStreamAsync();
            //Saves the memory stream as file.
            SaveService saveService = new();
            saveService.SaveAndView(selectedFile?.FileName ?? DefaultFileName, "application/vnd.oasis.opendocument.text", ms);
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
                string resourcePath = "SampleBrowser.Maui.Resources.DocIO.ODTToWord.odt";
                if (BaseConfig.IsIndividualSB)
                    resourcePath = "SampleBrowser.Maui.DocIO.Resources.DocIO.ODTToWord.odt";
                using Stream? fileStream = assembly.GetManifestResourceStream(resourcePath);
                fileStream?.CopyTo(ms);
            }
            ms.Position = 0;
            return ms;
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
