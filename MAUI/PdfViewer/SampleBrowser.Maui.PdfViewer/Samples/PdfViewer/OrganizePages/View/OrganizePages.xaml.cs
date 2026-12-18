using SampleBrowser.Maui.Base;

namespace SampleBrowser.Maui.PdfViewer.SfPdfViewer;

/// <summary>
/// Demonstrates how to extend the built-in Page Organizer toolbars with Extract Pages,
/// Import Document and Save As actions by using the public PageOrganizer APIs.
/// </summary>
public partial class OrganizePages : SampleView
{
    readonly OrganizePagesToolbarCustomizer toolbarCustomizer;

    public OrganizePages()
    {
        InitializeComponent();
        toolbarCustomizer = new OrganizePagesToolbarCustomizer(PdfViewer);
        toolbarCustomizer.Attach();
    }


    /// <summary>
    /// Handles when leaving the current page.
    /// </summary>
    public override void OnDisappearing()
    {
        base.OnDisappearing();
        toolbarCustomizer.Detach();
        PdfViewer?.UnloadDocument();
        PdfViewer?.Handler?.DisconnectHandler();
    }
}
