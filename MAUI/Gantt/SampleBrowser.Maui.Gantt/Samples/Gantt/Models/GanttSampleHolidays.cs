using Syncfusion.Maui.Gantt;

namespace SampleBrowser.Maui.Gantt.SfGantt;

/// <summary>
/// Builds the sample holidays for the current year, so they always line up with the sample task dates.
/// </summary>
internal static class GanttSampleHolidays
{
	internal static GanttHoliday PresidentsDay() => Create(NthWeekday(DateTime.Now.Year, 2, DayOfWeek.Monday, 3), "Presidents Day");

	internal static GanttHoliday GoodFriday() => Create(Easter(DateTime.Now.Year).AddDays(-2), "Good Friday");

	internal static GanttHoliday EasterMonday() => Create(Easter(DateTime.Now.Year).AddDays(1), "Easter Monday");

	internal static GanttHoliday MemorialDay()
	{
		var day = new DateTime(DateTime.Now.Year, 5, 31);
		while (day.DayOfWeek != DayOfWeek.Monday)
		{
			day = day.AddDays(-1);
		}

		return Create(day, "Memorial Day");
	}

	internal static GanttHoliday SpringBreak()
	{
		var start = Easter(DateTime.Now.Year).AddDays(8);
		return new GanttHoliday { From = start, To = start.AddDays(2), Label = "Spring break" };
	}

	static GanttHoliday Create(DateTime date, string label) => new GanttHoliday { From = date, To = date, Label = label };

	static DateTime NthWeekday(int year, int month, DayOfWeek weekday, int n)
	{
		var day = new DateTime(year, month, 1);
		while (day.DayOfWeek != weekday)
		{
			day = day.AddDays(1);
		}

		return day.AddDays(7 * (n - 1));
	}

	// Anonymous Gregorian algorithm for Easter Sunday.
	static DateTime Easter(int year)
	{
		var a = year % 19;
		var b = year / 100;
		var c = year % 100;
		var d = b / 4;
		var e = b % 4;
		var f = (b + 8) / 25;
		var g = (b - f + 1) / 3;
		var h = (19 * a + b - d - g + 15) % 30;
		var i = c / 4;
		var k = c % 4;
		var l = (32 + 2 * e + 2 * i - h - k) % 7;
		var m = (a + 11 * h + 22 * l) / 451;
		var month = (h + l - 7 * m + 114) / 31;
		var day = ((h + l - 7 * m + 114) % 31) + 1;
		return new DateTime(year, month, day);
	}
}
