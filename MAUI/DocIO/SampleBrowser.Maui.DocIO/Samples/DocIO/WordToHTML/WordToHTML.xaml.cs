using Microsoft.Maui.Controls;
using SampleBrowser.Maui.Base;
#if DOCIOSB
using SampleBrowser.Maui.DocIO.Services;
#else
using SampleBrowser.Maui.Services;
#endif
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using System;
using System.IO;
using System.Reflection;

namespace SampleBrowser.Maui.DocIO.DocIO
{
    /// <summary>
    /// Integration logic for xaml.
    /// </summary>
    public partial class WordToHTML : SampleView
    {
        #region Fields
        private readonly Assembly assembly;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes component.
        /// </summary>
        public WordToHTML()
        {
            InitializeComponent();
            assembly = typeof(WordToHTML).GetTypeInfo().Assembly;
#if ANDROID || IOS
            stkLayout.HorizontalOptions = LayoutOptions.Center;
            btnViewTemplate.HorizontalOptions = LayoutOptions.Center;
            btnGenerateDocument.HorizontalOptions = LayoutOptions.Center;
#endif
        }
        #endregion

        #region Events
        /// <summary>
        /// Converts the Word document to HTML or MHTML file.
        /// </summary>
        private void Button_Click(object? sender, EventArgs e)
        {
            //Gets the input Word document.
            string resourcePath = "SampleBrowser.Maui.Resources.DocIO.WordToHTML.docx";
            if (BaseConfig.IsIndividualSB)
                resourcePath = "SampleBrowser.Maui.DocIO.Resources.DocIO.WordToHTML.docx";
            using Stream? fileStream = assembly.GetManifestResourceStream(resourcePath);
            //Creates a new Word document instance.
            using WordDocument document = new();
            //Opens an existing Word document.
            document.Open(fileStream, FormatType.Automatic);

            #region Document SaveOption
            using MemoryStream ms = new();
            SaveService saveService = new();
            if (radioMhtml.IsChecked)
            {
                //Saves the MHTML file to the memory stream.
                document.Save(ms, FormatType.Mhtml);
                ms.Position = 0;
                //Saves the memory stream as file.
                saveService.SaveAndView("WordToHTML.mhtml", "multipart/related", ms);
            }
            else
            {
                //Saves the HTML file to the memory stream.
                document.Save(ms, FormatType.Html);
                ms.Position = 0;
                //Saves the memory stream as file.
                saveService.SaveAndView("WordToHTML.html", "application/html", ms);
            }
            #endregion Document SaveOption
        }

        /// <summary>
        /// Opens the input template Word document.
        /// </summary>
        private void ButtonView_Click(object? sender, EventArgs e)
        {
            //Gets the input Word document.
            string resourcePath = "SampleBrowser.Maui.Resources.DocIO.WordToHTML.docx";
            if (BaseConfig.IsIndividualSB)
                resourcePath = "SampleBrowser.Maui.DocIO.Resources.DocIO.WordToHTML.docx";
            using Stream? fileStream = assembly.GetManifestResourceStream(resourcePath);
            using MemoryStream ms = new();
            fileStream!.CopyTo(ms);
            ms.Position = 0;
            //Saves the memory stream as file.
            SaveService saveService = new();
            saveService.SaveAndView("WordToHTML.docx", "application/msword", ms);
        }
        #endregion
    }
}
