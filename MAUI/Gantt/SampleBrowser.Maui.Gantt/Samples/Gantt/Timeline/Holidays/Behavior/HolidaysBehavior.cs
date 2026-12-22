using SampleBrowser.Maui.Base;
using Syncfusion.Maui.Gantt;

namespace SampleBrowser.Maui.Gantt.SfGantt;

public class HolidaysBehavior : Behavior<SampleView>
{
	Syncfusion.Maui.Gantt.SfGantt? gantt;
	Syncfusion.Maui.Buttons.SfSwitch? showHolidays;
	Syncfusion.Maui.Buttons.SfSwitch? highlightWeekends;

	protected override void OnAttachedTo(SampleView bindable)
	{
		base.OnAttachedTo(bindable);
		gantt = bindable.FindByName<Syncfusion.Maui.Gantt.SfGantt>("gantt");
		showHolidays = bindable.FindByName<Syncfusion.Maui.Buttons.SfSwitch>("showHolidays");
		showHolidays.StateChanged += OnshowHolidaysChanged;
		highlightWeekends = bindable.FindByName<Syncfusion.Maui.Buttons.SfSwitch>("highlightWeekends");
		highlightWeekends.StateChanged += OnhighlightWeekendsChanged;
	}

	protected override void OnDetachingFrom(SampleView bindable)
	{
		if (showHolidays != null)
		{
			showHolidays.StateChanged -= OnshowHolidaysChanged;
			showHolidays = null;
		}
		if (highlightWeekends != null)
		{
			highlightWeekends.StateChanged -= OnhighlightWeekendsChanged;
			highlightWeekends = null;
		}
		gantt = null;
		base.OnDetachingFrom(bindable);
	}

	void OnshowHolidaysChanged(object? sender, Syncfusion.Maui.Buttons.SwitchStateChangedEventArgs e)
	{
		if (gantt != null && e.NewValue != null)
		{
			gantt.ShowHolidays = (bool)e.NewValue;
		}
	}

	void OnhighlightWeekendsChanged(object? sender, Syncfusion.Maui.Buttons.SwitchStateChangedEventArgs e)
	{
		if (gantt != null && e.NewValue != null)
		{
			gantt.HighlightWeekends = (bool)e.NewValue;
		}
	}
}
