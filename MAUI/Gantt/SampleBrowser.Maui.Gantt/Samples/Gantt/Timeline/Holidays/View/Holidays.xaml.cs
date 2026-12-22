using SampleBrowser.Maui.Base;

namespace SampleBrowser.Maui.Gantt.SfGantt;

public partial class Holidays : SampleView
{
	public Holidays()
	{
		InitializeComponent();
		gantt.Holidays.Add(GanttSampleHolidays.PresidentsDay());
		gantt.Holidays.Add(GanttSampleHolidays.GoodFriday());
		gantt.Holidays.Add(GanttSampleHolidays.SpringBreak());
	}
}
