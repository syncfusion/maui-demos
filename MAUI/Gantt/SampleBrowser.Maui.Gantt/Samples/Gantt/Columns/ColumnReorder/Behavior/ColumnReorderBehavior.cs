using SampleBrowser.Maui.Base;
using Syncfusion.Maui.Gantt;

namespace SampleBrowser.Maui.Gantt.SfGantt;

public class ColumnReorderBehavior : Behavior<SampleView>
{
	Syncfusion.Maui.Gantt.SfGantt? gantt;
	Syncfusion.Maui.Buttons.SfSwitch? allowReordering;

	protected override void OnAttachedTo(SampleView bindable)
	{
		base.OnAttachedTo(bindable);
		gantt = bindable.FindByName<Syncfusion.Maui.Gantt.SfGantt>("gantt");
		allowReordering = bindable.FindByName<Syncfusion.Maui.Buttons.SfSwitch>("allowReordering");
		allowReordering.StateChanged += OnallowReorderingChanged;
	}

	protected override void OnDetachingFrom(SampleView bindable)
	{
		if (allowReordering != null)
		{
			allowReordering.StateChanged -= OnallowReorderingChanged;
			allowReordering = null;
		}
		gantt = null;
		base.OnDetachingFrom(bindable);
	}

	void OnallowReorderingChanged(object? sender, Syncfusion.Maui.Buttons.SwitchStateChangedEventArgs e)
	{
		if (gantt != null && e.NewValue != null)
		{
			gantt.AllowReordering = (bool)e.NewValue;
		}
	}
}
