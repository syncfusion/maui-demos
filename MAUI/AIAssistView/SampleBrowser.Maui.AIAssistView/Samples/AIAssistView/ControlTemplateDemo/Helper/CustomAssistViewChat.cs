using Syncfusion.Maui.AIAssistView;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    public class CustomAssistViewChat : AssistViewChat
    {
        public CustomAssistViewChat(Syncfusion.Maui.AIAssistView.SfAIAssistView aIAssistView) : base(aIAssistView)
        {
        }
    }

    public class CustomAssistView : Syncfusion.Maui.AIAssistView.SfAIAssistView
    {
        public static readonly BindableProperty AssistChatViewProperty =
       BindableProperty.Create(nameof(AssistChatView), typeof(CustomAssistViewChat), typeof(CustomAssistView));

        public CustomAssistView()
        {
            this.RequestEditor.TextChanged += RequestEditor_TextChanged;
            if (this.Attachments is System.Collections.Specialized.INotifyCollectionChanged attachments)
            {
                attachments.CollectionChanged += Attachments_CollectionChanged;
            }
        }

        private void Attachments_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (this.BindingContext is ControlTemplateViewModel viewmodel)
            {
                UpdateSendIcon(viewmodel, viewmodel.InputText);
            }
        }

        private void UpdateSendIcon(ControlTemplateViewModel viewmodel, string? text)
        {
            bool hasAttachments = this.Attachments != null && this.Attachments.Count > 0;
            viewmodel.EnableSendIcon = viewmodel.enableNewChatIcon && (!string.IsNullOrEmpty(text) || hasAttachments);
        }

        private void RequestEditor_TextChanged(object? sender, TextChangedEventArgs e)
        {
            var viewmodel = this.BindingContext as ControlTemplateViewModel;
            if (viewmodel != null)
            {
                viewmodel.InputText = e.NewTextValue;
                UpdateSendIcon(viewmodel, e.NewTextValue);
            }
        }

        public CustomAssistViewChat AssistChatView
        {
            get { return (CustomAssistViewChat)this.GetValue(AssistChatViewProperty); }
            set { this.SetValue(AssistChatViewProperty, value); }
        }
        protected override AssistViewChat CreateAssistChat()
        {
            AssistChatView = new CustomAssistViewChat(this);
            return AssistChatView;
        }
    }
}
