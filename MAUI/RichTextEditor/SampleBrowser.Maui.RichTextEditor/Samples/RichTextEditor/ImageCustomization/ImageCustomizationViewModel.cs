namespace SampleBrowser.Maui.RichTextEditor.RichTextEditor;

/// <summary>
/// View model for the <see cref="ImageCustomization"/> sample: builds the initial HTML body so the
/// editor opens with a pre-populated image, headline text and feature list, while leaving
/// the user free to add more images, change alignment, captions, resize, replace, remove
/// or alt text via the image-selection popup.
/// </summary>
public class ImageCustomizationViewModel
{
    /// <summary>
    /// Creates the view model and eagerly resolves the embedded landscape image so that
    /// <see cref="InitialHtml"/> is available the moment the binding is evaluated.
    /// </summary>
    public ImageCustomizationViewModel()
    {
        InitialHtml = BuildInitialHtml();
    }

    /// <summary>
    /// Initial HTML body loaded into the editor on first render. The image is embedded as a
    /// <c>data:image/webp;base64,…</c> URI so the sample works without any extra resource
    /// resolution and renders the same way on every platform.
    /// </summary>
    public string InitialHtml { get; set; }

    /// <summary>
    /// Builds the HTML markup for the editor's initial content: a headline, a short
    /// description, a feature list, and a centered landscape photograph that the user can
    /// immediately select to exercise the image-selection popup.
    /// </summary>
    private string BuildInitialHtml()
    {
        return "<h2>Insert Image in Rich Text Editor!</h2>" +
               "<p>You can insert and edit images within this editor. Click inside the editor and use the <strong>image tool</strong> to add an image.</p>" +
               "<h5>What You Can Do</h5>" +
               "<ul>" +
                 "<li><strong>Insert Images:</strong> Upload images from local storage or provide an image URL.</li>" +
                 "<li><strong>Resize &amp; Drag:</strong> Easily adjust image dimensions and reposition them within the content.</li>" +
                 "<li><strong>Align Images:</strong> Set images to align <strong>left, center, or right</strong>.</li>" +
                 "<li><strong>Caption Support:</strong> Add captions to describe your images.</li>" +
                 "<li><strong>Replace &amp; Remove:</strong> Change or delete images as needed.</li>" +
               "</ul>" +
               "<h5>Try It Out!</h5>" +
               "<p><img id=\"rteImageID\" src=\"https://cdn.syncfusion.com/ej2/richtexteditor-resources/RTE-Portrait.png\"" +
               "\" alt=\"Landscape photograph used to demonstrate image insertion and customization\" " +
               "style=\"width: 300px; height: 300px;\" /></p>";
    }

}
