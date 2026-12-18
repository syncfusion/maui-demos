using SampleBrowser.Maui.Base;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    public partial class CitationViewer : SampleView
    {
        public CitationViewer()
        {
            InitializeComponent();

            // SfSourceChipView exposes only a Clicked event (no Command), so the tap is forwarded to the ViewModel command.
            this.citationChip.Clicked += (_, _) => this.viewModel.CitationSelectedCommand.Execute(null);
        }
    }
}
