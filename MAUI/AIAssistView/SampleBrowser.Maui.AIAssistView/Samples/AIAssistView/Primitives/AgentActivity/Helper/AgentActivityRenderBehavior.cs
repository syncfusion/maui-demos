using Microsoft.Maui.Controls;
using Syncfusion.Maui.AIAssistView;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// Renders the current agent message into AssistAgentActivityContainerView each time the ViewModel
    /// publishes a new snapshot. The container has no bindable message property, so this behavior
    /// forwards the binding to its RenderActivityMessage method.
    /// </summary>
    public class AgentActivityRenderBehavior : Behavior<AssistAgentActivityContainerView>
    {
        public static readonly BindableProperty MessageProperty =
            BindableProperty.Create(nameof(Message), typeof(IAssistItem), typeof(AgentActivityRenderBehavior), propertyChanged: OnMessageChanged);

        private AssistAgentActivityContainerView? view;

        public IAssistItem? Message
        {
            get => (IAssistItem?)GetValue(MessageProperty);
            set => SetValue(MessageProperty, value);
        }

        protected override void OnAttachedTo(AssistAgentActivityContainerView bindable)
        {
            base.OnAttachedTo(bindable);
            view = bindable;
            Render();
        }

        protected override void OnDetachingFrom(AssistAgentActivityContainerView bindable)
        {
            view = null;
            base.OnDetachingFrom(bindable);
        }

        private static void OnMessageChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is AgentActivityRenderBehavior behavior)
            {
                behavior.Render();
            }
        }

        private void Render()
        {
            if (view is not null && Message is not null)
            {
                view.RenderActivityMessage(Message);
            }
        }
    }
}
