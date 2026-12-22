using SampleBrowser.Maui.Base;
#if PDFSB
using SampleBrowser.Maui.Pdf.Services;
#else
using SampleBrowser.Maui.Services;
#endif
using Syncfusion.Drawing;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using System;
using System.IO;
using System.Reflection;
using PointF = Syncfusion.Drawing.PointF;

namespace SampleBrowser.Maui.Pdf.Pdf
{
    public partial class ImageInsertion : SampleView
    {
        #region Constructor
        /// <summary>
        /// Initializes component.
        /// </summary>
        public ImageInsertion()
        {
            InitializeComponent();
        }
        #endregion

        #region Events
        /// <summary>
        /// Add table in a PowerPoint Presentation file.
        /// </summary>
        private void OnButtonClicked(object? sender, EventArgs e)
        {
            //Create a new PDF document.
            PdfDocument document = new();
            //Add page to the PDF document. 
            PdfPage page = document.Pages.Add();
            //Create font with size and style. 
            PdfStandardFont font = new(PdfFontFamily.Helvetica, 12, PdfFontStyle.Bold);
            //Create PDF graphics for the page.
            PdfGraphics graphics = page.Graphics;
            //Draw text to PDF page with font and location. 
            graphics.DrawString("JPEG Image", font, PdfBrushes.Blue, new PointF(0, 40));

            //Get the image file stream from assembly.
            Assembly assembly = typeof(Certificate).GetTypeInfo().Assembly;
            string basePath = "SampleBrowser.Maui.Resources.Pdf.";
            if (BaseConfig.IsIndividualSB)
                basePath = "SampleBrowser.Maui.Pdf.Resources.Pdf.";
            Stream? jpgImageStream = assembly.GetManifestResourceStream(basePath + "Xamarin_JPEG.jpg");

            //Create new image from stream. 
            PdfImage jpgImage = new PdfBitmap(jpgImageStream);
            //Draw the JPEG image
            graphics.DrawImage(jpgImage, new RectangleF(0, 70, 515, 215));
            //Draw text to PDF page with font and location. 
            graphics.DrawString("PNG Image", font, PdfBrushes.Blue, new PointF(0, 355));

            //Get the image file stream from assembly. 
            Stream? pngImageStream = assembly.GetManifestResourceStream(basePath + "Xamarin_PNG.png");

            //Create new image from stream. 
            PdfImage pngImage = new PdfBitmap(pngImageStream);
            //Draw the PNG image
            graphics.DrawImage(pngImage, new RectangleF(0, 375, 199, 300));

            //Draw text to PDF page with font and location. 
            graphics.DrawString("Stencil Mask", font, PdfBrushes.Blue, new PointF(250, 355));

            //Get the image file stream from assembly. 
            Stream? stencilImageStream = assembly.GetManifestResourceStream(basePath + "stencil-mask.png");

            //Load the PNG image as PdfBitmap and apply stencil mask from alpha channel.
            PdfBitmap stencilImage = new PdfBitmap(stencilImageStream);
            stencilImage.Mask = PdfStencilMask.FromAlpha();
            graphics.DrawImage(stencilImage, new RectangleF(230, 385, 280, 260));

            //Saves the PDF to the memory stream.
            using MemoryStream stream = new();
            document.Save(stream);
            document.Close();
            stream.Position = 0;
            //Saves the memory stream as file.
            SaveService saveService = new();
            saveService.SaveAndView("ImageInsertion.pdf", "application/pdf", stream);
        }
        #endregion
    }
}
