using SampleBrowser.Maui.Base;
using Syncfusion.Maui.Gantt;

namespace SampleBrowser.Maui.Gantt.SfGantt;

public class EditingBehavior : Behavior<SampleView>
{
	Syncfusion.Maui.Gantt.SfGantt? gantt;
	Syncfusion.Maui.Buttons.SfSwitch? allowEditing;
	Syncfusion.Maui.Buttons.SfSwitch? allowTaskbarEditing;
	Syncfusion.Maui.Buttons.SfSwitch? allowAdding;
	Syncfusion.Maui.Buttons.SfSwitch? allowDeleting;

	protected override void OnAttachedTo(SampleView bindable)
	{
		base.OnAttachedTo(bindable);
		gantt = bindable.FindByName<Syncfusion.Maui.Gantt.SfGantt>("gantt");
		allowEditing = bindable.FindByName<Syncfusion.Maui.Buttons.SfSwitch>("allowEditing");
		allowEditing.StateChanged += OnallowEditingChanged;
		allowTaskbarEditing = bindable.FindByName<Syncfusion.Maui.Buttons.SfSwitch>("allowTaskbarEditing");
		allowTaskbarEditing.StateChanged += OnallowTaskbarEditingChanged;
		allowAdding = bindable.FindByName<Syncfusion.Maui.Buttons.SfSwitch>("allowAdding");
		allowAdding.StateChanged += OnallowAddingChanged;
		allowDeleting = bindable.FindByName<Syncfusion.Maui.Buttons.SfSwitch>("allowDeleting");
		allowDeleting.StateChanged += OnallowDeletingChanged;
	}

	protected override void OnDetachingFrom(SampleView bindable)
	{
		if (allowEditing != null)
		{
			allowEditing.StateChanged -= OnallowEditingChanged;
			allowEditing = null;
		}
		if (allowTaskbarEditing != null)
		{
			allowTaskbarEditing.StateChanged -= OnallowTaskbarEditingChanged;
			allowTaskbarEditing = null;
		}
		if (allowAdding != null)
		{
			allowAdding.StateChanged -= OnallowAddingChanged;
			allowAdding = null;
		}
		if (allowDeleting != null)
		{
			allowDeleting.StateChanged -= OnallowDeletingChanged;
			allowDeleting = null;
		}
		gantt = null;
		base.OnDetachingFrom(bindable);
	}

	void OnallowEditingChanged(object? sender, Syncfusion.Maui.Buttons.SwitchStateChangedEventArgs e)
	{
		if (gantt != null && e.NewValue != null)
		{
			gantt.EditSettings.AllowEditing = (bool)e.NewValue;
		}
	}

	void OnallowTaskbarEditingChanged(object? sender, Syncfusion.Maui.Buttons.SwitchStateChangedEventArgs e)
	{
		if (gantt != null && e.NewValue != null)
		{
			gantt.EditSettings.AllowTaskbarEditing = (bool)e.NewValue;
		}
	}

	void OnallowAddingChanged(object? sender, Syncfusion.Maui.Buttons.SwitchStateChangedEventArgs e)
	{
		if (gantt != null && e.NewValue != null)
		{
			gantt.EditSettings.AllowAdding = (bool)e.NewValue;
		}
	}

	void OnallowDeletingChanged(object? sender, Syncfusion.Maui.Buttons.SwitchStateChangedEventArgs e)
	{
		if (gantt != null && e.NewValue != null)
		{
			gantt.EditSettings.AllowDeleting = (bool)e.NewValue;
		}
	}
}
