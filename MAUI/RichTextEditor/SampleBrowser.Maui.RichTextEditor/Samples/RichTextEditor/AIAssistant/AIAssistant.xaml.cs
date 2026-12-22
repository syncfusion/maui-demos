using SampleBrowser.Maui.Base;
using Syncfusion.Maui.RichTextEditor;

namespace SampleBrowser.Maui.RichTextEditor.RichTextEditor;

/// <summary>
/// Shows the AI Assistant integration of the rich text editor: the AICommands dropdown with
/// the predefined actions and the AIQuery button for a free-form prompt.
/// </summary>
public partial class AIAssistant : SampleView
{
    /// <summary>
    /// The view model that owns the conversation and stands in for the AI service.
    /// </summary>
    private readonly AIAssistantViewModel _viewModel = new AIAssistantViewModel();

    /// <summary>
    /// Initializes a new instance of the <see cref="AIAssistant"/> class.
    /// </summary>
    public AIAssistant()
    {
        InitializeComponent();
        this.BindingContext = _viewModel;
    }

}
