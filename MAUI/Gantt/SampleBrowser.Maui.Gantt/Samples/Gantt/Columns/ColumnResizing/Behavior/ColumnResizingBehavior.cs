using SampleBrowser.Maui.Base;
using Syncfusion.Maui.Gantt;

namespace SampleBrowser.Maui.Gantt.SfGantt;

public class ColumnResizingBehavior : Behavior<SampleView>
{
	Syncfusion.Maui.Gantt.SfGantt? gantt;
	Syncfusion.Maui.Buttons.SfSwitch? allowResizing;

	protected override void OnAttachedTo(SampleView bindable)
	{
		base.OnAttachedTo(bindable);
		gantt = bindable.FindByName<Syncfusion.Maui.Gantt.SfGantt>("gantt");
		allowResizing = bindable.FindByName<Syncfusion.Maui.Buttons.SfSwitch>("allowResizing");
		allowResizing.StateChanged += OnallowResizingChanged;
	}

	protected override void OnDetachingFrom(SampleView bindable)
	{
		if (allowResizing != null)
		{
			allowResizing.StateChanged -= OnallowResizingChanged;
			allowResizing = null;
		}
		gantt = null;
		base.OnDetachingFrom(bindable);
	}

	void OnallowResizingChanged(object? sender, Syncfusion.Maui.Buttons.SwitchStateChangedEventArgs e)
	{
		if (gantt != null && e.NewValue != null)
		{
			gantt.AllowResizing = (bool)e.NewValue;
		}
	}
}
