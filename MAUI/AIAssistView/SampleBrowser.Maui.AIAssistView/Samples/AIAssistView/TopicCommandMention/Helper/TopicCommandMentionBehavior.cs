using Microsoft.Maui.Controls;
using SampleBrowser.Maui.Base;
using Syncfusion.Maui.AIAssistView;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// Synchronizes prompt command selections from the assist view with the
    /// <see cref="TopicCommandMentionViewModel"/> by updating the active command.
    /// </summary>
    internal sealed class TopicCommandMentionBehavior : Behavior<SampleView>
    {
        /// <summary>
        /// References the associated assist view instance.
        /// </summary>
        private Syncfusion.Maui.AIAssistView.SfAIAssistView? assistView;

        /// <summary>
        /// References the view model used by the Topic and Command Mention sample.
        /// </summary>
        private TopicCommandMentionViewModel? viewModel;

        /// <summary>
        /// Attaches the behavior to the specified view and subscribes to
        /// assist view events.
        /// </summary>
        /// <param name="bindable">
        /// The view to which the behavior is attached.
        /// </param>
        protected override void OnAttachedTo(SampleView bindable)
        {
            base.OnAttachedTo(bindable);
            this.assistView = bindable.FindByName<Syncfusion.Maui.AIAssistView.SfAIAssistView>("sfAIAssistView");
            this.viewModel = bindable.BindingContext as TopicCommandMentionViewModel;

            if (this.assistView != null)
            {
                this.assistView.PromptCommandSelected += this.OnPromptCommandSelected;
            }
        }

        /// <summary>
        /// Detaches the behavior from the specified view and unsubscribes
        /// from assist view events.
        /// </summary>
        /// <param name="bindable">
        /// The view from which the behavior is detached.
        /// </param>
        protected override void OnDetachingFrom(SampleView bindable)
        {
            if (this.assistView != null)
            {
                this.assistView.PromptCommandSelected -= this.OnPromptCommandSelected;
            }

            this.assistView = null;
            this.viewModel = null;
            base.OnDetachingFrom(bindable);
        }

        /// <summary>
        /// Updates the active command in the view model when a prompt command
        /// is selected from the assist view.
        /// </summary>
        /// <param name="sender">
        /// The source of the event.
        /// </param>
        /// <param name="e">
        /// Contains information about the selected prompt command.
        /// </param>
        private void OnPromptCommandSelected(object? sender, PromptCommandSelectedEventArgs e)
        {
            if (this.viewModel != null)
            {
                this.viewModel.ActiveCommand = e.Command;
            }
        }
    }
}
