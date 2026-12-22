using SampleBrowser.Maui.Base;
using Syncfusion.Maui.Gantt;

namespace SampleBrowser.Maui.Gantt.SfGantt;

public class RowDragAndDropBehavior : Behavior<SampleView>
{
	Syncfusion.Maui.Gantt.SfGantt? gantt;
	Syncfusion.Maui.Buttons.SfSwitch? allowRowDragAndDrop;

	protected override void OnAttachedTo(SampleView bindable)
	{
		base.OnAttachedTo(bindable);
		gantt = bindable.FindByName<Syncfusion.Maui.Gantt.SfGantt>("gantt");
		allowRowDragAndDrop = bindable.FindByName<Syncfusion.Maui.Buttons.SfSwitch>("allowRowDragAndDrop");
		allowRowDragAndDrop.StateChanged += OnallowRowDragAndDropChanged;
	}

	protected override void OnDetachingFrom(SampleView bindable)
	{
		if (allowRowDragAndDrop != null)
		{
			allowRowDragAndDrop.StateChanged -= OnallowRowDragAndDropChanged;
			allowRowDragAndDrop = null;
		}
		gantt = null;
		base.OnDetachingFrom(bindable);
	}

	void OnallowRowDragAndDropChanged(object? sender, Syncfusion.Maui.Buttons.SwitchStateChangedEventArgs e)
	{
		if (gantt != null && e.NewValue != null)
		{
			gantt.AllowRowDragAndDrop = (bool)e.NewValue;
		}
	}
}
