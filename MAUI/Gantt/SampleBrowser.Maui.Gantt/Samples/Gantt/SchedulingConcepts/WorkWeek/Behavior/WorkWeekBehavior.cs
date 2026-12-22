using SampleBrowser.Maui.Base;
using Syncfusion.Maui.Gantt;

namespace SampleBrowser.Maui.Gantt.SfGantt;

public class WorkWeekBehavior : Behavior<SampleView>
{
	Syncfusion.Maui.Gantt.SfGantt? gantt;
	Syncfusion.Maui.Buttons.SfSwitch? highlightWeekends;

	protected override void OnAttachedTo(SampleView bindable)
	{
		base.OnAttachedTo(bindable);
		gantt = bindable.FindByName<Syncfusion.Maui.Gantt.SfGantt>("gantt");
		highlightWeekends = bindable.FindByName<Syncfusion.Maui.Buttons.SfSwitch>("highlightWeekends");
		highlightWeekends.StateChanged += OnhighlightWeekendsChanged;
	}

	protected override void OnDetachingFrom(SampleView bindable)
	{
		if (highlightWeekends != null)
		{
			highlightWeekends.StateChanged -= OnhighlightWeekendsChanged;
			highlightWeekends = null;
		}
		gantt = null;
		base.OnDetachingFrom(bindable);
	}

	void OnhighlightWeekendsChanged(object? sender, Syncfusion.Maui.Buttons.SwitchStateChangedEventArgs e)
	{
		if (gantt != null && e.NewValue != null)
		{
			gantt.HighlightWeekends = (bool)e.NewValue;
		}
	}
}
