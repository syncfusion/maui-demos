namespace SampleBrowser.Maui.Ribbon.SfRibbon
{
    using SampleBrowser.Maui.Base;

    /// <summary>
    /// Provides the view for the Getting Started sample.
    /// </summary>
    public partial class GettingStarted : SampleView
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GettingStarted"/> class.
        /// </summary>
        public GettingStarted()
        {
            InitializeComponent();

#if WINDOWS || MACCATALYST
            GettingStartedDesktopUI gettingStartedDesktop = new GettingStartedDesktopUI();
            this.Content = gettingStartedDesktop;
            this.OptionView = gettingStartedDesktop.OptionView;
#elif ANDROID || IOS
            GettingStartedMobileUI gettingStartedMobile = new GettingStartedMobileUI();
            this.Content = gettingStartedMobile;
            this.OptionView = gettingStartedMobile.OptionView;
#endif
        }
    }
}
