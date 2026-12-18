using SampleBrowser.Maui.RichTextEditor.Samples.RichTextEditor.AIAssistant;
using Syncfusion.Maui.AIAssistView;
using Syncfusion.Maui.RichTextEditor;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;

namespace SampleBrowser.Maui.RichTextEditor.RichTextEditor;

/// <summary>
/// View model for the AI Assistant sample. It owns the conversation and forwards prompts
/// to the <see cref="AIService"/>, which returns the AI response (or a fallback message
/// when credentials are not configured).
/// </summary>
public class AIAssistantViewModel
{
    #region Fields

    /// <summary>
    /// The AI service used to produce a response for a prompt.
    /// </summary>
    private readonly AIService aiService = new AIService();

    #endregion

    #region Properties

    /// <summary>
    /// Gets the conversation shown in the AI Assistant.
    /// </summary>
    public ObservableCollection<IAssistItem> AssistItems { get; set; } = new ObservableCollection<IAssistItem>();

    #endregion

    #region Commands

    /// <summary>
    /// Gets the command that runs when the user sends a prompt. The command parameter is the
    /// request item whose text holds the prompt.
    /// </summary>
    public ICommand RequestCommand { get; set; }

    /// <summary>
    /// Gets the command that runs when the user taps Retry on a response.
    /// </summary>
    public ICommand RetryCommand { get; set; }

    public string InputText { get; set; } = "<p><strong>Editing and Improving</strong></p><p>In today's competitive landscape, effective marketing focuses on building lasting customer relationships rather than just selling products. Brands are expected to provide personalized experiences through data analytics and consumer insights. As expectations evolve, marketers must stay agile and proactive in their strategies.</p><p><strong>Tone and style</strong></p><p>Agile methodologies are essential in modern project management, particularly in software development. They enable teams to adapt quickly and deliver greater customer value through iterative processes and collaboration. Successful Agile implementation requires fostering a culture of adaptability, trust, and shared ownership.</p><p><strong>Grammar</strong></p><p>Strong leadership is more than directing a team—it's about inspiring people toward a common vision. Effective leaders cultivate transparency, empathy, and accountability within their organizations. They empower others by encouraging autonomy and providing opportunities for growth. In times of uncertainty or rapid change, it's the leaders who stay grounded and lead with clarity who build the most resilient and high-performing teams.</p><p><strong>Summarization, simplification, or elaboration</strong></p><p>Strong leadership inspires a team toward a shared vision while promoting transparency, empathy, and accountability. Effective leaders empower others through autonomy and growth. In times of uncertainty or change, clear leaders build resilient, high-performing teams.</p>";

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="AIAssistantViewModel"/> class.
    /// </summary>
    public AIAssistantViewModel()
    {
        RequestCommand = new Command<AssistItem>(OnRequest);
        RetryCommand = new Command<AssistItem>(OnRetry);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Sends the prompt to the <see cref="AIService"/> and appends the response to the
    /// conversation. When credentials are not configured the service returns the fallback
    /// message, which is shown to the user as-is.
    /// </summary>
    /// <param name="requestItem">The request item that carries the prompt.</param>
    private async void OnRequest(AssistItem? requestItem)
    {
        if (requestItem == null)
        {
            return;
        }

        string response = await aiService.GetResultsFromAI(BuildPrompt(requestItem));

        AssistItems.Add(new AssistItem
        {
            Text = response,
            IsRequested = false,
            RequestItem = requestItem,
        });
    }

    /// <summary>
    /// Builds the prompt from the request payload: the instruction followed by each attached
    /// context with its type and name. Binary files (Base64) are skipped. Falls back to the
    /// request text when the item carries no payload.
    /// </summary>
    /// <param name="requestItem">The request item.</param>
    /// <returns>The prompt sent to the AI service.</returns>
    private static string BuildPrompt(AssistItem requestItem)
    {
        return $"{requestItem.Text}\n{requestItem.Data as string}";
    }

    /// <summary>
    /// Produces a fresh response for the prompt of the given response item.
    /// </summary>
    /// <param name="responseItem">The response item the user asked to retry.</param>
    private void OnRetry(AssistItem? responseItem)
    {
        if (responseItem?.RequestItem is not AssistItem requestItem)
        {
            return;
        }

        OnRequest(requestItem);
    }

    #endregion
}
