using SampleBrowser.Maui.Base;
using Syncfusion.Maui.Gantt;

namespace SampleBrowser.Maui.Gantt.SfGantt;

public class SortingBehavior : Behavior<SampleView>
{
	Syncfusion.Maui.Gantt.SfGantt? gantt;
	Syncfusion.Maui.Buttons.SfSwitch? allowMultiSorting;

	protected override void OnAttachedTo(SampleView bindable)
	{
		base.OnAttachedTo(bindable);
		gantt = bindable.FindByName<Syncfusion.Maui.Gantt.SfGantt>("gantt");
		allowMultiSorting = bindable.FindByName<Syncfusion.Maui.Buttons.SfSwitch>("allowMultiSorting");
		allowMultiSorting.StateChanged += OnallowMultiSortingChanged;
	}

	protected override void OnDetachingFrom(SampleView bindable)
	{
		if (allowMultiSorting != null)
		{
			allowMultiSorting.StateChanged -= OnallowMultiSortingChanged;
			allowMultiSorting = null;
		}
		gantt = null;
		base.OnDetachingFrom(bindable);
	}

	void OnallowMultiSortingChanged(object? sender, Syncfusion.Maui.Buttons.SwitchStateChangedEventArgs e)
	{
		if (gantt != null && e.NewValue != null)
		{
			gantt.AllowMultiSorting = (bool)e.NewValue;
		}
	}
}
