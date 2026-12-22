using SampleBrowser.Maui.Base;
using Syncfusion.Maui.Gantt;

namespace SampleBrowser.Maui.Gantt.SfGantt;

public class BaselineBehavior : Behavior<SampleView>
{
	Syncfusion.Maui.Gantt.SfGantt? gantt;
	Syncfusion.Maui.Buttons.SfSwitch? renderBaseline;

	protected override void OnAttachedTo(SampleView bindable)
	{
		base.OnAttachedTo(bindable);
		gantt = bindable.FindByName<Syncfusion.Maui.Gantt.SfGantt>("gantt");
		renderBaseline = bindable.FindByName<Syncfusion.Maui.Buttons.SfSwitch>("renderBaseline");
		renderBaseline.StateChanged += OnrenderBaselineChanged;
	}

	protected override void OnDetachingFrom(SampleView bindable)
	{
		if (renderBaseline != null)
		{
			renderBaseline.StateChanged -= OnrenderBaselineChanged;
			renderBaseline = null;
		}
		gantt = null;
		base.OnDetachingFrom(bindable);
	}

	void OnrenderBaselineChanged(object? sender, Syncfusion.Maui.Buttons.SwitchStateChangedEventArgs e)
	{
		if (gantt != null && e.NewValue != null)
		{
			gantt.RenderBaseline = (bool)e.NewValue;
		}
	}
}
