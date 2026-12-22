using Microsoft.Maui.Controls;
using Syncfusion.Maui.AIAssistView;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// Binds a ViewModel-owned tool call to the standalone ToolCallCardView.
    /// The card has no bindable tool property, so this behavior forwards the Part binding to it.
    /// </summary>
    public class ToolCallCardBindingBehavior : Behavior<ToolCallCardView>
    {
        public static readonly BindableProperty PartProperty =
            BindableProperty.Create(nameof(Part), typeof(AssistToolCallPartItem), typeof(ToolCallCardBindingBehavior), propertyChanged: OnPartChanged);

        private ToolCallCardView? view;

        public AssistToolCallPartItem? Part
        {
            get => (AssistToolCallPartItem?)GetValue(PartProperty);
            set => SetValue(PartProperty, value);
        }

        protected override void OnAttachedTo(ToolCallCardView bindable)
        {
            base.OnAttachedTo(bindable);
            view = bindable;
            Bind();
        }

        protected override void OnDetachingFrom(ToolCallCardView bindable)
        {
            view = null;
            base.OnDetachingFrom(bindable);
        }

        private static void OnPartChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is ToolCallCardBindingBehavior behavior)
            {
                behavior.Bind();
            }
        }

        private void Bind()
        {
            if (view is not null && Part is not null)
            {
                view.BindToToolCallPart(Part);
            }
        }
    }
}
