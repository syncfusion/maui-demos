using SampleBrowser.Maui.Base;
using Syncfusion.Maui.Gantt;

namespace SampleBrowser.Maui.Gantt.SfGantt;

public class SchedulingModeBehavior : Behavior<SampleView>
{
	Syncfusion.Maui.Gantt.SfGantt? gantt;
	Syncfusion.Maui.Inputs.SfComboBox? taskMode;

	protected override void OnAttachedTo(SampleView bindable)
	{
		base.OnAttachedTo(bindable);
		gantt = bindable.FindByName<Syncfusion.Maui.Gantt.SfGantt>("gantt");
		taskMode = bindable.FindByName<Syncfusion.Maui.Inputs.SfComboBox>("taskMode");
		taskMode.SelectionChanged += OntaskModeChanged;
	}

	protected override void OnDetachingFrom(SampleView bindable)
	{
		if (taskMode != null)
		{
			taskMode.SelectionChanged -= OntaskModeChanged;
			taskMode = null;
		}
		gantt = null;
		base.OnDetachingFrom(bindable);
	}

	void OntaskModeChanged(object? sender, Syncfusion.Maui.Inputs.SelectionChangedEventArgs e)
	{
		if (gantt != null && taskMode?.SelectedItem is string value)
		{
			if (Enum.TryParse(value, out GanttScheduleMode mode))
			{
				gantt.TaskMode = mode;
			}
		}
	}
}
