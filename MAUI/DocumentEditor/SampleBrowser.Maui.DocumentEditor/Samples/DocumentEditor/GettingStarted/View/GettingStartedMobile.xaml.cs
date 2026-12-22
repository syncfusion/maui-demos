using SampleBrowser.Maui.Base;
using Syncfusion.Maui.DocumentEditor;
namespace SampleBrowser.Maui.DocumentEditor.SfDocumentEditor;

public partial class GettingStartedMobile : SampleView
{
	public GettingStartedMobile()
	{
		InitializeComponent();
        DocumentEditor.EditorReady += async (_, _) =>
        {

            using Stream stream =
                await FileSystem.OpenAppPackageFileAsync("GettingStarted.docx");

            await DocumentEditor.OpenDocumentAsync(
                stream,
                DocumentFormat.Docx,
                "GettingStarted.docx");

        };
    }
  
}