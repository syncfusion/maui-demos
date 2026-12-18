using SampleBrowser.Maui.Base;
using SampleBrowser.Maui.Services;
using Syncfusion.Maui.TreeGrid.Exporting;

namespace SampleBrowser.Maui.TreeGrid.SfTreeGrid;

public partial class Exporting : SampleView
{
    public Exporting()
    {
        InitializeComponent();
    }

    private void Button_Clicked(object? sender, EventArgs e)
    {
        #region Pdf Document
        MemoryStream stream = new MemoryStream();
        TreeGridPdfExportingController pdfExport = new TreeGridPdfExportingController();
        TreeGridPdfExportingOption option = new TreeGridPdfExportingOption();
        var pdfDoc = pdfExport.ExportToPdf(this.treeGrid, option);
        pdfDoc.Save(stream);
        pdfDoc.Close(true);
        SaveService saveService = new();
        saveService.SaveAndView("ExportFeature.pdf", "application/pdf", stream);
        #endregion
    }



    private void Button_Clicked_1(object? sender, EventArgs e)
    {
        #region Excel Document
        TreeGridExcelExportingController excelExport = new TreeGridExcelExportingController();
        TreeGridExcelExportingOption option = new TreeGridExcelExportingOption();
        var excelEngine = excelExport.ExportToExcel(this.treeGrid, option);
        var workbook = excelEngine.Excel.Workbooks[0];
        MemoryStream stream = new MemoryStream();
        workbook.SaveAs(stream);
        workbook.Close();
        excelEngine.Dispose();
        string OutputFilename = "ExportFeature.xlsx";
        SaveService saveService = new();
        saveService.SaveAndView(OutputFilename, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", stream);
        #endregion
    }
}
