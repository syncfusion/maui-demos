namespace SampleBrowser.Maui.RichTextEditor.RichTextEditor;

/// <summary>
/// Persists an exported document. The editor only generates the document; where it is
/// stored is decided by the application through the platform implementations of this class.
/// </summary>
public partial class SaveService
{
    /// <summary>
    /// Saves the exported document stream to a user-selected or platform-appropriate location.
    /// </summary>
    /// <param name="fileName">The file name, including the extension (for example "Document.pdf").</param>
    /// <param name="contentType">The MIME type of the document.</param>
    /// <param name="stream">The exported document stream.</param>
    /// <returns><see langword="true"/> when the file was saved; <see langword="false"/> when the user cancelled.</returns>
    public partial Task<bool> SaveAsync(string fileName, string contentType, MemoryStream stream);
}
