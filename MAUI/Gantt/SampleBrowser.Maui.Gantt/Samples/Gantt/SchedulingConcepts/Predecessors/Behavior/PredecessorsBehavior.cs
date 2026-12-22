using SampleBrowser.Maui.Base;
using Syncfusion.Maui.Gantt;

namespace SampleBrowser.Maui.Gantt.SfGantt;

public class PredecessorsBehavior : Behavior<SampleView>
{
	Syncfusion.Maui.Gantt.SfGantt? gantt;
	Syncfusion.Maui.Buttons.SfSwitch? enableValidation;
	Syncfusion.Maui.Buttons.SfSwitch? autoOffset;

	protected override void OnAttachedTo(SampleView bindable)
	{
		base.OnAttachedTo(bindable);
		gantt = bindable.FindByName<Syncfusion.Maui.Gantt.SfGantt>("gantt");
		enableValidation = bindable.FindByName<Syncfusion.Maui.Buttons.SfSwitch>("enableValidation");
		enableValidation.StateChanged += OnenableValidationChanged;
		autoOffset = bindable.FindByName<Syncfusion.Maui.Buttons.SfSwitch>("autoOffset");
		autoOffset.StateChanged += OnautoOffsetChanged;
	}

	protected override void OnDetachingFrom(SampleView bindable)
	{
		if (enableValidation != null)
		{
			enableValidation.StateChanged -= OnenableValidationChanged;
			enableValidation = null;
		}
		if (autoOffset != null)
		{
			autoOffset.StateChanged -= OnautoOffsetChanged;
			autoOffset = null;
		}
		gantt = null;
		base.OnDetachingFrom(bindable);
	}

	void OnenableValidationChanged(object? sender, Syncfusion.Maui.Buttons.SwitchStateChangedEventArgs e)
	{
		if (gantt != null && e.NewValue != null)
		{
			gantt.EnablePredecessorValidation = (bool)e.NewValue;
		}
	}

	void OnautoOffsetChanged(object? sender, Syncfusion.Maui.Buttons.SwitchStateChangedEventArgs e)
	{
		if (gantt != null && e.NewValue != null)
		{
			gantt.AutoUpdatePredecessorOffset = (bool)e.NewValue;
		}
	}
}
