using Syncfusion.Maui.RichTextEditor;
using SampleBrowser.Maui.Base;

namespace SampleBrowser.Maui.RichTextEditor.RichTextEditor;

/// <summary>
/// Demonstrates editing a business document and exporting it to Word and PDF.
/// </summary>
public partial class ExportToWordPdf : SampleView
{
    private const string PdfContentType = "application/pdf";
    private const string WordContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
    private const string MarkdownContentType = "text/markdown";

    private readonly SaveService saveService = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="ExportToWordPdf"/> class.
    /// </summary>
    public ExportToWordPdf()
    {
        InitializeComponent();
    }

    private async void OnPdfExported(object? sender, RichTextEditorExportedEventArgs e)
    {
        await SaveExportedAsync(e, "RichTextEditor.pdf", PdfContentType);
    }

    private async void OnWordExported(object? sender, RichTextEditorExportedEventArgs e)
    {
        await SaveExportedAsync(e, "RichTextEditor.docx", WordContentType);
    }

    private async void OnMarkdownExported(object? sender, RichTextEditorExportedEventArgs e)
    {
        await SaveExportedAsync(e, "RichTextEditor.md", MarkdownContentType);
    }

    private async Task SaveExportedAsync(RichTextEditorExportedEventArgs e, string fileName, string contentType)
    {
         if (!e.IsSuccessful || e.Stream == null)
         {
             await ShowMessageAsync("Export failed", e.Message ?? "The document could not be exported.");
             return;
         }

         try
         {
             using (e.Stream)
             {
                 bool saved = await saveService.SaveAsync(fileName, contentType, e.Stream);
                 if (saved)
                 {
                     await ShowMessageAsync("Export completed", $"{fileName} was saved successfully.");
                 }
             }
         }
         catch (Exception ex)
         {
             await ShowMessageAsync("Export failed", ex.Message);
         }
    }

    private static Task ShowMessageAsync(string title, string message)
    {
        return MainThread.InvokeOnMainThreadAsync(async () =>
        {
            var page = Application.Current?.Windows[0].Page;
            if (page != null)
            {
                await page.DisplayAlertAsync(title, message, "OK");
            }
        });
    }
}
