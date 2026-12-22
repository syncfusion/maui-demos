namespace SampleBrowser.Maui.Ribbon.SfRibbon
{
    using SampleBrowser.Maui.Base;
    using Syncfusion.Maui.Ribbon;

    /// <summary>
    /// Provides the view for the Getting Started sample for the mobile UI.
    /// </summary>
    public partial class GettingStartedMobileUI : SampleView
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GettingStartedMobileUI"/> class.
        /// </summary>
        public GettingStartedMobileUI()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles the checked state change of a ribbon toggle button and logs its text to the event log.
        /// </summary>
        /// <param name="sender">The <see cref="SfRibbonToggleButton"/> that raised the event.</param>
        /// <param name="e">The event data.</param>
        private void OnRibbonButtonClick(object? sender, EventArgs e)
        {
            if (sender is SfRibbonButton ribbonButton)
            {
                this.viewModel.AddLog(ribbonButton.Text?.ToString() ?? string.Empty);
            }
            else if (sender is SfRibbonSplitButton ribbonSplitButton)
            {
                this.viewModel.AddLog(ribbonSplitButton.Text?.ToString() ?? string.Empty);
            }
        }

        /// <summary>
        /// Handles the click of a ribbon button and logs its text to the event log.
        /// </summary>
        /// <param name="sender">The <see cref="SfRibbonButton"/> that raised the event.</param>
        /// <param name="e">The event data.</param>
        private void OnRibbonToggleButtonChecked(object? sender, EventArgs e)
        {
            if (sender is SfRibbonToggleButton ribbonToggleButton)
            {
                this.viewModel.AddLog(ribbonToggleButton.Text?.ToString() ?? string.Empty);
            }
        }
    }
}
