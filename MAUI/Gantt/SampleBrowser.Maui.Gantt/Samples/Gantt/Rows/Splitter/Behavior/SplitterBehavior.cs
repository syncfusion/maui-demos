using SampleBrowser.Maui.Base;
using Syncfusion.Maui.Gantt;

namespace SampleBrowser.Maui.Gantt.SfGantt;

public class SplitterBehavior : Behavior<SampleView>
{
	Syncfusion.Maui.Gantt.SfGantt? gantt;
	Syncfusion.Maui.Inputs.SfComboBox? splitterPosition;
	Syncfusion.Maui.Inputs.SfComboBox? splitterView;
	Syncfusion.Maui.Buttons.SfSwitch? allowSplitterResize;

	protected override void OnAttachedTo(SampleView bindable)
	{
		base.OnAttachedTo(bindable);
		gantt = bindable.FindByName<Syncfusion.Maui.Gantt.SfGantt>("gantt");
		splitterPosition = bindable.FindByName<Syncfusion.Maui.Inputs.SfComboBox>("splitterPosition");
		splitterPosition.SelectionChanged += OnsplitterPositionChanged;
		splitterView = bindable.FindByName<Syncfusion.Maui.Inputs.SfComboBox>("splitterView");
		splitterView.SelectionChanged += OnsplitterViewChanged;
		allowSplitterResize = bindable.FindByName<Syncfusion.Maui.Buttons.SfSwitch>("allowSplitterResize");
		allowSplitterResize.StateChanged += OnallowSplitterResizeChanged;
	}

	protected override void OnDetachingFrom(SampleView bindable)
	{
		if (splitterPosition != null)
		{
			splitterPosition.SelectionChanged -= OnsplitterPositionChanged;
			splitterPosition = null;
		}
		if (splitterView != null)
		{
			splitterView.SelectionChanged -= OnsplitterViewChanged;
			splitterView = null;
		}
		if (allowSplitterResize != null)
		{
			allowSplitterResize.StateChanged -= OnallowSplitterResizeChanged;
			allowSplitterResize = null;
		}
		gantt = null;
		base.OnDetachingFrom(bindable);
	}

	void OnsplitterPositionChanged(object? sender, Syncfusion.Maui.Inputs.SelectionChangedEventArgs e)
	{
		if (gantt != null && splitterPosition?.SelectedItem is string value)
		{
			gantt.SplitterSettings.Position = value;
		}
	}

	void OnsplitterViewChanged(object? sender, Syncfusion.Maui.Inputs.SelectionChangedEventArgs e)
	{
		if (gantt != null && splitterView?.SelectedItem is string value)
		{
			if (Enum.TryParse(value, out GanttSplitterView view))
			{
				gantt.SplitterSettings.View = view;
			}
		}
	}

	void OnallowSplitterResizeChanged(object? sender, Syncfusion.Maui.Buttons.SwitchStateChangedEventArgs e)
	{
		if (gantt != null && e.NewValue != null)
		{
			gantt.SplitterSettings.AllowResize = (bool)e.NewValue;
		}
	}
}
