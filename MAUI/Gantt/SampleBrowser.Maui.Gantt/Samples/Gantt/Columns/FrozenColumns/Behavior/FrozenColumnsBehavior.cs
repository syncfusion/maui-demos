using SampleBrowser.Maui.Base;
using Syncfusion.Maui.Gantt;

namespace SampleBrowser.Maui.Gantt.SfGantt;

public class FrozenColumnsBehavior : Behavior<SampleView>
{
	Syncfusion.Maui.Gantt.SfGantt? gantt;
	Syncfusion.Maui.Inputs.SfComboBox? frozenColumns;

	protected override void OnAttachedTo(SampleView bindable)
	{
		base.OnAttachedTo(bindable);
		gantt = bindable.FindByName<Syncfusion.Maui.Gantt.SfGantt>("gantt");
		frozenColumns = bindable.FindByName<Syncfusion.Maui.Inputs.SfComboBox>("frozenColumns");
		frozenColumns.SelectionChanged += OnfrozenColumnsChanged;
	}

	protected override void OnDetachingFrom(SampleView bindable)
	{
		if (frozenColumns != null)
		{
			frozenColumns.SelectionChanged -= OnfrozenColumnsChanged;
			frozenColumns = null;
		}
		gantt = null;
		base.OnDetachingFrom(bindable);
	}

	void OnfrozenColumnsChanged(object? sender, Syncfusion.Maui.Inputs.SelectionChangedEventArgs e)
	{
		if (gantt != null && frozenColumns?.SelectedItem is string value)
		{
			if (int.TryParse(value, out var count))
			{
				gantt.FrozenColumns = count;
			}
		}
	}
}
