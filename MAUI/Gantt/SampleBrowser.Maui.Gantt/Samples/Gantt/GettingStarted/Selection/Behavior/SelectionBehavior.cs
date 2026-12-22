using SampleBrowser.Maui.Base;
using Syncfusion.Maui.Gantt;

namespace SampleBrowser.Maui.Gantt.SfGantt;

public class SelectionBehavior : Behavior<SampleView>
{
	Syncfusion.Maui.Gantt.SfGantt? gantt;
	Syncfusion.Maui.Inputs.SfComboBox? selectionMode;
	Syncfusion.Maui.Buttons.SfSwitch? allowSelection;
	Syncfusion.Maui.Buttons.SfSwitch? scrollToTaskbar;

	protected override void OnAttachedTo(SampleView bindable)
	{
		base.OnAttachedTo(bindable);
		gantt = bindable.FindByName<Syncfusion.Maui.Gantt.SfGantt>("gantt");
		selectionMode = bindable.FindByName<Syncfusion.Maui.Inputs.SfComboBox>("selectionMode");
		selectionMode.SelectionChanged += OnselectionModeChanged;
		allowSelection = bindable.FindByName<Syncfusion.Maui.Buttons.SfSwitch>("allowSelection");
		allowSelection.StateChanged += OnallowSelectionChanged;
		scrollToTaskbar = bindable.FindByName<Syncfusion.Maui.Buttons.SfSwitch>("scrollToTaskbar");
		scrollToTaskbar.StateChanged += OnscrollToTaskbarChanged;
	}

	protected override void OnDetachingFrom(SampleView bindable)
	{
		if (selectionMode != null)
		{
			selectionMode.SelectionChanged -= OnselectionModeChanged;
			selectionMode = null;
		}
		if (allowSelection != null)
		{
			allowSelection.StateChanged -= OnallowSelectionChanged;
			allowSelection = null;
		}
		if (scrollToTaskbar != null)
		{
			scrollToTaskbar.StateChanged -= OnscrollToTaskbarChanged;
			scrollToTaskbar = null;
		}
		gantt = null;
		base.OnDetachingFrom(bindable);
	}

	void OnselectionModeChanged(object? sender, Syncfusion.Maui.Inputs.SelectionChangedEventArgs e)
	{
		if (gantt != null && selectionMode?.SelectedItem is string value)
		{
			if (Enum.TryParse(value, out Syncfusion.Maui.TreeGrid.TreeGridSelectionMode mode))
			{
				gantt.GanttSelectionSettings.SelectionMode = mode;
			}
		}
	}

	void OnallowSelectionChanged(object? sender, Syncfusion.Maui.Buttons.SwitchStateChangedEventArgs e)
	{
		if (gantt != null && e.NewValue != null)
		{
			gantt.AllowSelection = (bool)e.NewValue;
		}
	}

	void OnscrollToTaskbarChanged(object? sender, Syncfusion.Maui.Buttons.SwitchStateChangedEventArgs e)
	{
		if (gantt != null && e.NewValue != null)
		{
			gantt.ScrollToTaskbarOnClick = (bool)e.NewValue;
		}
	}
}
