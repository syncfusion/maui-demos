using SampleBrowser.Maui.Base;

namespace SampleBrowser.Maui.Gantt.SfGantt;

public partial class WorkWeek : SampleView
{
	public WorkWeek()
	{
		InitializeComponent();
		gantt.Holidays.Add(GanttSampleHolidays.GoodFriday());
		gantt.Holidays.Add(GanttSampleHolidays.EasterMonday());
		gantt.Holidays.Add(GanttSampleHolidays.MemorialDay());
	}
}
