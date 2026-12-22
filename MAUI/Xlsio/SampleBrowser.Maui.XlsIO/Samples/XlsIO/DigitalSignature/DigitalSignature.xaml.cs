using SampleBrowser.Maui.Base;
using SampleBrowser.Maui.Services;
using Syncfusion.Office;
using Syncfusion.XlsIO;
using System;
using System.IO;
using System.Reflection;

namespace SampleBrowser.Maui.XlsIO.XlsIO;

public partial class DigitalSignature : SampleView
{
    #region Constructor
    /// <summary>
    /// DigitalSignature constructor
    /// </summary>
    public DigitalSignature()
    {
        this.InitializeComponent();
    }
    #endregion

    #region Events
    /// <summary>
    /// Creates an Excel workbook, signs it digitally and saves it.
    /// </summary>
    /// <param name="sender">Contains a reference to the control/object that raised the event</param>
    /// <param name="e">Contains the event data</param>
    private void SignWorkbook(object? sender, EventArgs e)
    {
        using ExcelEngine excelEngine = new();
        Syncfusion.XlsIO.IApplication application = excelEngine.Excel;
        application.DefaultVersion = ExcelVersion.Xlsx;
        IWorkbook workbook = application.Workbooks.Create(1);
        AddContentToWorksheet(workbook.Worksheets[0]);

        //Signs the workbook with the .pfx certificate.
        OfficeDigitalSignatureCertificate certificate = CreateCertificate();
        SignatureSettings settings = new()
        {
            Comments = "Approved",
            //Sets the signature standard.
            XmlDsigLevel = xades.IsChecked ? XmlDsigLevel.XAdEsEpes : XmlDsigLevel.XmlDSig
        };
        workbook.AddDigitalSignature(certificate, settings);

        using MemoryStream ms = new();
        workbook.SaveAs(ms);
        ms.Position = 0;
        SaveService saveService = new();
        saveService.SaveAndView("DigitalSignature.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", ms);
        workbook.Close();
    }
    #endregion

    #region Helper methods
    /// <summary>
    /// OfficeDigitalSignatureCertificate only accepts a file path, so the embedded
    /// certificate is extracted to a temporary file, loaded and then deleted.
    /// </summary>
    private static OfficeDigitalSignatureCertificate CreateCertificate()
    {
        string resourcePath = "SampleBrowser.Maui.Resources.XlsIO.Certificate.pfx";
        if (BaseConfig.IsIndividualSB)
            resourcePath = "SampleBrowser.Maui.XlsIO.Resources.XlsIO.Certificate.pfx";

        Assembly assembly = typeof(DigitalSignature).GetTypeInfo().Assembly;
        string certificatePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".pfx");
        try
        {
            using (Stream certificateStream = assembly.GetManifestResourceStream(resourcePath)!)
            using (FileStream certificateFile = new(certificatePath, FileMode.Create, FileAccess.Write))
                certificateStream.CopyTo(certificateFile);
            return new OfficeDigitalSignatureCertificate(certificatePath, "password123");
        }
        finally
        {
            File.Delete(certificatePath);
        }
    }

    private static void AddContentToWorksheet(IWorksheet worksheet)
    {
        worksheet.Range["A1"].Text = "INVOICE";
        worksheet.Range["A1"].CellStyle.Font.Bold = true;
        worksheet.Range["A1"].CellStyle.Font.Size = 24;
        worksheet.Range["A3"].Text = "This invoice has been generated for the goods and services provided as per our agreement.";
        worksheet.Range["A4"].Text = "We value your business and look forward to serving you again in the future.";
    }
    #endregion
}
