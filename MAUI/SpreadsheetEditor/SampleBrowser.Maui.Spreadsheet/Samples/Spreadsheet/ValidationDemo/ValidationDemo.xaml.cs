using SampleBrowser.Maui.Base;

namespace SampleBrowser.Maui.Spreadsheet.SfSpreadsheet;

public partial class ValidationDemo : SampleView
{
	public ValidationDemo()
	{
		InitializeComponent();
		SpreadsheetSampleLoader.Attach(this, SpreadsheetWorkbooks.ValidationDemoJson);
	}
}
