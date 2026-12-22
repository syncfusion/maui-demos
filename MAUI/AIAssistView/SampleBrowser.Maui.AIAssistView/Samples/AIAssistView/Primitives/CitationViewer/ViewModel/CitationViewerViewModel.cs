using System.Collections.Generic;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Syncfusion.Maui.AIAssistView;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// Supplies the Markdown answer and its sources. Selecting the citation chip opens the preview popup.
    /// </summary>
    public class CitationViewerViewModel : PrimitiveViewModelBase
    {
        private bool isPreviewOpen;

        public CitationViewerViewModel()
        {
            Answer = CitationViewerMockData.AnswerMarkdown;
            Sources = CitationViewerMockData.CreateSources();
            CitationSelectedCommand = new Command(() => IsPreviewOpen = true);
        }

        public string Answer { get; }

        public IList<Syncfusion.Maui.AIAssistView.SourceInfo> Sources { get; }

        public bool IsPreviewOpen
        {
            get => isPreviewOpen;
            set => SetProperty(ref isPreviewOpen, value);
        }

        public ICommand CitationSelectedCommand { get; }
    }
}
