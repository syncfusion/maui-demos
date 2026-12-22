using SampleBrowser.Maui.Base;
using Syncfusion.Maui.DocumentEditor;
namespace SampleBrowser.Maui.DocumentEditor.SfDocumentEditor;

public partial class ReadOnly : SampleView
{
	public ReadOnly()
	{
		InitializeComponent();

        DocumentEditor.EditorReady += async (_, _) =>
        {
            using Stream stream =
                await FileSystem.OpenAppPackageFileAsync("ContentControlData.docx");

            await DocumentEditor.OpenDocumentAsync(
                stream,
                DocumentFormat.Docx,
                "ContentControlData.docx");
        };

    }
}