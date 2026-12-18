using SampleBrowser.Maui.Base;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// Hands the assist view to the view model once the sample is loaded.
    /// </summary>
    class GenerativeUIBehavior : Behavior<SampleView>
    {
        #region Fields

        /// <summary>
        /// The view model of the sample.
        /// </summary>
        private GenerativeUIViewModel? viewModel;

        /// <summary>
        /// The view that hosts the generative UI blocks.
        /// </summary>
        private Syncfusion.Maui.AIAssistView.SfAIAssistView? assistView;

        #endregion

        #region Overrides

        protected override void OnAttachedTo(SampleView bindable)
        {
            this.assistView = bindable.FindByName<Syncfusion.Maui.AIAssistView.SfAIAssistView>("sfAIAssistView");
            this.viewModel = bindable.BindingContext as GenerativeUIViewModel;
            if (this.assistView != null && this.viewModel != null)
            {
                this.viewModel.Attach(this.assistView);
            }

            base.OnAttachedTo(bindable);
        }

        protected override void OnDetachingFrom(SampleView bindable)
        {
            this.assistView = null;
            this.viewModel = null;
            base.OnDetachingFrom(bindable);
        }

        #endregion
    }
}
