using SampleBrowser.Maui.Base;
using Syncfusion.Maui.DocumentEditor;
namespace SampleBrowser.Maui.DocumentEditor.SfDocumentEditor;

public partial class Ruler : SampleView
{

    public Ruler()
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

    private void OnCheckBoxStateChanged(object? sender, Syncfusion.Maui.Buttons.StateChangedEventArgs e)
    {
        if (e.IsChecked != null)
        {
            DocumentEditor.ShowRuler = (bool)e.IsChecked;
        }
    }
}