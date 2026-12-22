using SampleBrowser.Maui.Base;
using Syncfusion.Maui.Gantt;

namespace SampleBrowser.Maui.Gantt.SfGantt;

public partial class RowDragAndDrop : SampleView
{
	public RowDragAndDrop()
	{
		InitializeComponent();
	}

	void OnRowDragStarting(object? sender, RowDragStartingEventArgs e)
	{
		// The first task is locked in place.
		if (e.Data.OfType<GanttSampleTask>().Any(t => t.Id == 1))
		{
			e.Cancel = true;
		}
	}
}
