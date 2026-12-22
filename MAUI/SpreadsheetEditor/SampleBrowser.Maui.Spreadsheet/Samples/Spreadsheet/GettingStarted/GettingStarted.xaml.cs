using SampleBrowser.Maui.Base;
using Syncfusion.Maui.Core;
using Syncfusion.Maui.Spreadsheet;

namespace SampleBrowser.Maui.Spreadsheet.SfSpreadsheet;

public partial class GettingStarted : SampleView
{
	public GettingStarted()
	{
		InitializeComponent();

		LoadData();
	}

	private async void LoadData()
	{
        // Keep the control invisible until the workbook is applied, so the engine's
        // initial empty sheet is never shown. The busy indicator covers that time.
        Spreadsheet.Opacity = 0;
        BusyIndicator.IsRunning = true;
        try
        {
            // OpenAsync() before initialization hands the file to the host with its start-up message, so the
            // workbook is built once with the document instead of an empty sheet plus a later file.open.
            // MauiAsset files are not on disk on Android, so read them through the app package.
            using (Stream fileStream = await FileSystem.OpenAppPackageFileAsync("Data/GettingStarted.xlsx"))
            {
                await Spreadsheet.OpenAsync(fileStream, "GettingStarted.xlsx", CancellationToken.None);
            }
        }
        finally
        {
            Spreadsheet.Opacity = 1;
            BusyIndicator.IsRunning = false;
            BusyIndicator.IsVisible = false;
        }
	}

}
