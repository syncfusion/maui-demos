using SampleBrowser.Maui.Base;
using Syncfusion.Maui.DocumentEditor;
namespace SampleBrowser.Maui.DocumentEditor.SfDocumentEditor;

public partial class ChartPage : SampleView
{
	public ChartPage()
	{
		InitializeComponent();

        DocumentEditor.EditorReady += async (_, _) =>
        {
            using Stream stream =
                await FileSystem.OpenAppPackageFileAsync("ProductReport.docx");

            await DocumentEditor.OpenDocumentAsync(
                stream,
                DocumentFormat.Docx,
                "ProductReport.docx");
        };

    }
}