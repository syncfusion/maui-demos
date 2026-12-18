using Microsoft.Maui.Controls;
using Syncfusion.Maui.AIAssistView;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// Chooses the request or response DataTemplate for a transcript item from AssistItem.IsRequested.
    /// </summary>
    public class ConversationMessageTemplateSelector : DataTemplateSelector
    {
        public DataTemplate RequestTemplate { get; set; } = null!;

        public DataTemplate ResponseTemplate { get; set; } = null!;

        protected override DataTemplate OnSelectTemplate(object item, BindableObject container) =>
            item is AssistItem { IsRequested: true } ? RequestTemplate : ResponseTemplate;
    }
}
