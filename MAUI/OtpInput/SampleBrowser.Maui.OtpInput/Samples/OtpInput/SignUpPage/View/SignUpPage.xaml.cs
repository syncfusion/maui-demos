namespace SampleBrowser.Maui.OtpInput.OtpInput;
using SampleBrowser.Maui.Base;
public partial class SignUpPage : SampleView
{
	public SignUpPage()
	{
		InitializeComponent();
#if ANDROID || IOS
		Content = new SignUpMobile();
#elif WINDOWS || MACCATALYST
		Content = new SignUpDesktop();
#endif
	}
}