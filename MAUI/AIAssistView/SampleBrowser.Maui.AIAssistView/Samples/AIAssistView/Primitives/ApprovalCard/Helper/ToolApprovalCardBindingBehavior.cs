using Microsoft.Maui.Controls;
using Syncfusion.Maui.AIAssistView;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// Binds the ViewModel's approval request to ToolApprovalCardView. The card's Approve/Deny
    /// decision is not used: the sample resolves approvals itself, so no user input is needed.
    /// </summary>
    public class ToolApprovalCardBindingBehavior : Behavior<ToolApprovalCardView>
    {
        public static readonly BindableProperty PartProperty =
            BindableProperty.Create(nameof(Part), typeof(AssistToolCallPartItem), typeof(ToolApprovalCardBindingBehavior), propertyChanged: OnPartChanged);

        private ToolApprovalCardView? view;

        public AssistToolCallPartItem? Part
        {
            get => (AssistToolCallPartItem?)GetValue(PartProperty);
            set => SetValue(PartProperty, value);
        }

        protected override void OnAttachedTo(ToolApprovalCardView bindable)
        {
            base.OnAttachedTo(bindable);
            view = bindable;
            Bind();
        }

        protected override void OnDetachingFrom(ToolApprovalCardView bindable)
        {
            view = null;
            base.OnDetachingFrom(bindable);
        }

        private static void OnPartChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is ToolApprovalCardBindingBehavior behavior)
            {
                behavior.Bind();
            }
        }

        private void Bind()
        {
            if (view is not null && Part is not null)
            {
                // Offer the two scopes the card defaults to (Once and Always); no timeout override.
                view.BindToApprovalRequest(Part, new[] { ApprovalScope.Once, ApprovalScope.Always });
            }
        }
    }
}
