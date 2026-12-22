using SampleBrowser.Maui.Base;
using System.ComponentModel;

namespace SampleBrowser.Maui.PdfViewer.SfPdfViewer
{
    /// <summary>
    /// View model of the Organize Pages sample. It supplies the document shown in the PDF viewer.
    /// </summary>
    internal class OrganizePagesViewModel : INotifyPropertyChanged
    {
        private Stream? _documentStream;
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Gets or sets the PDF document as a stream.
        /// </summary>
        public Stream? DocumentStream
        {
            get => _documentStream;
            set
            {
                _documentStream = value;
                OnPropertyChanged(nameof(DocumentStream));
            }
        }

        public OrganizePagesViewModel()
        {
            string fileName = "PDF_Succinctly.pdf";
            string basePath = "SampleBrowser.Maui.Resources.Pdf.";
            if (BaseConfig.IsIndividualSB)
                basePath = "SampleBrowser.Maui.PdfViewer.Samples.Pdf.";
            DocumentStream = this.GetType().Assembly.GetManifestResourceStream(basePath + fileName);
        }

        public void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
