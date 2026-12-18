using SampleBrowser.Maui.Base;
using SampleBrowser.Maui.Services;
using Syncfusion.Maui.DataGrid;
using Syncfusion.Maui.DataGrid.Exporting;

namespace SampleBrowser.Maui.DataGrid.SfDataGrid;

public partial class MultiRowViewExporting : SampleView
{
	public MultiRowViewExporting()
	{
		InitializeComponent();

        if (DeviceInfo.Platform == DevicePlatform.WinUI || DeviceInfo.Platform == DevicePlatform.MacCatalyst)
        {
            // Row 0 - Column 3
            dataGrid.Columns.Add(new DataGridTextColumn()
            {
                MappingName = "Country",
                HeaderText = "Country",
                Row = 0,
                Column = 3
            });

            // Row 1
            dataGrid.Columns.Add(new DataGridTextColumn()
            {
                MappingName = "City",
                HeaderText = "City",
                Row = 1,
                Column = 1
            });

            dataGrid.Columns.Add(new DataGridTextColumn()
            {
                MappingName = "Telephone",
                HeaderText = "Telephone",
                Row = 1,
                Column = 2
            });

            dataGrid.Columns.Add(new DataGridTextColumn()
            {
                MappingName = "Department",
                HeaderText = "Department",
                Row = 1,
                Column = 3
            });

            // Row 2
            dataGrid.Columns.Add(new DataGridTextColumn()
            {
                MappingName = "About",
                HeaderText = "About",
                Row = 2,
                Column = 0,
                ColumnSpan = 3
            });

            dataGrid.Columns.Add(new DataGridDateColumn()
            {
                MappingName = "DateOfBirth",
                HeaderText = "DateOfBirth",
                Row = 2,
                Column = 3,
                CellTextAlignment = TextAlignment.Start,
                HeaderTextAlignment = TextAlignment.Start,
            });
        }
        else
        {
            // Android / iOS (3 columns)

            dataGrid.Columns.Add(new DataGridTextColumn()
            {
                MappingName = "City",
                HeaderText = "City",
                Row = 1,
                Column = 1
            });

            dataGrid.Columns.Add(new DataGridTextColumn()
            {
                MappingName = "Telephone",
                HeaderText = "Telephone",
                Row = 1,
                Column = 2
            });

            dataGrid.Columns.Add(new DataGridTextColumn()
            {
                MappingName = "About",
                HeaderText = "About",
                Row = 2,
                Column = 0,
                ColumnSpan = 2
            });

            dataGrid.Columns.Add(new DataGridTextColumn()
            {
                MappingName = "DateOfBirth",
                HeaderText = "DateOfBirth",
                Row = 2,
                Column = 2,
                CellTextAlignment = TextAlignment.Start,
                HeaderTextAlignment = TextAlignment.Start,
            });
        }
    }

    private void Button_Clicked(object? sender, EventArgs e)
    {
        #region Pdf Document
        MemoryStream stream = new MemoryStream();
        DataGridPdfExportingController pdfExport = new DataGridPdfExportingController();
        DataGridPdfExportingOption option = new DataGridPdfExportingOption();
        option.CanExportMultiRowView = true;
        var pdfDoc = pdfExport.ExportToPdf(this.dataGrid, option);
        pdfDoc.Save(stream);
        pdfDoc.Close(true);
        SaveService saveService = new();
        saveService.SaveAndView("ExportFeature.pdf", "application/pdf", stream);
        #endregion
    }



    private void Button_Clicked_1(object? sender, EventArgs e)
    {
        #region Excel Document
        DataGridExcelExportingController excelExport = new DataGridExcelExportingController();
        DataGridExcelExportingOption option = new DataGridExcelExportingOption();
        option.CanExportMultiRowView = true;
        var excelEngine = excelExport.ExportToExcel(this.dataGrid, option);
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