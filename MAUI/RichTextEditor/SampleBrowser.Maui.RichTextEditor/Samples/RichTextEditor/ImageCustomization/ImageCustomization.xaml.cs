using SampleBrowser.Maui.Base;

namespace SampleBrowser.Maui.RichTextEditor.RichTextEditor;

/// <summary>
/// Demonstrates image insertion and customization in SfRichTextEditor. A
/// top toolbar with the formatting items shown in the reference screenshot and a
/// pre-populated image so the user can immediately exercise the image-selection popup
/// actions (alignment, caption, resize, replace, remove and alt text).
/// </summary>
public partial class ImageCustomization : SampleView
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImageCustomization"/> class.
    /// </summary>
    public ImageCustomization()
    {
        InitializeComponent();
        BindingContext = new ImageCustomizationViewModel();
    }
}
