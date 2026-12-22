using SampleBrowser.Maui.Base;
using Syncfusion.Maui.Gantt;

namespace SampleBrowser.Maui.Gantt.SfGantt;

public class RowHeightBehavior : Behavior<SampleView>
{
	Syncfusion.Maui.Gantt.SfGantt? gantt;
	Syncfusion.Maui.Inputs.SfComboBox? rowHeight;
	Syncfusion.Maui.Inputs.SfComboBox? taskbarHeight;
	Syncfusion.Maui.Inputs.SfComboBox? gridLines;
	Syncfusion.Maui.Inputs.SfComboBox? connectorWidth;

	protected override void OnAttachedTo(SampleView bindable)
	{
		base.OnAttachedTo(bindable);
		gantt = bindable.FindByName<Syncfusion.Maui.Gantt.SfGantt>("gantt");
		rowHeight = bindable.FindByName<Syncfusion.Maui.Inputs.SfComboBox>("rowHeight");
		rowHeight.SelectionChanged += OnrowHeightChanged;
		taskbarHeight = bindable.FindByName<Syncfusion.Maui.Inputs.SfComboBox>("taskbarHeight");
		taskbarHeight.SelectionChanged += OntaskbarHeightChanged;
		gridLines = bindable.FindByName<Syncfusion.Maui.Inputs.SfComboBox>("gridLines");
		gridLines.SelectionChanged += OngridLinesChanged;
		connectorWidth = bindable.FindByName<Syncfusion.Maui.Inputs.SfComboBox>("connectorWidth");
		connectorWidth.SelectionChanged += OnconnectorWidthChanged;
	}

	protected override void OnDetachingFrom(SampleView bindable)
	{
		if (rowHeight != null)
		{
			rowHeight.SelectionChanged -= OnrowHeightChanged;
			rowHeight = null;
		}
		if (taskbarHeight != null)
		{
			taskbarHeight.SelectionChanged -= OntaskbarHeightChanged;
			taskbarHeight = null;
		}
		if (gridLines != null)
		{
			gridLines.SelectionChanged -= OngridLinesChanged;
			gridLines = null;
		}
		if (connectorWidth != null)
		{
			connectorWidth.SelectionChanged -= OnconnectorWidthChanged;
			connectorWidth = null;
		}
		gantt = null;
		base.OnDetachingFrom(bindable);
	}

	void OnrowHeightChanged(object? sender, Syncfusion.Maui.Inputs.SelectionChangedEventArgs e)
	{
		if (gantt != null && rowHeight?.SelectedItem is string value)
		{
			if (double.TryParse(value, out var height))
			{
				gantt.RowHeight = height;
			}
		}
	}

	void OntaskbarHeightChanged(object? sender, Syncfusion.Maui.Inputs.SelectionChangedEventArgs e)
	{
		if (gantt != null && taskbarHeight?.SelectedItem is string value)
		{
			if (int.TryParse(value, out var height))
			{
				gantt.TaskbarHeight = height;
			}
		}
	}

	void OngridLinesChanged(object? sender, Syncfusion.Maui.Inputs.SelectionChangedEventArgs e)
	{
		if (gantt != null && gridLines?.SelectedItem is string value)
		{
			if (Enum.TryParse(value, out GridLine lines))
			{
				gantt.GridLines = lines;
			}
		}
	}

	void OnconnectorWidthChanged(object? sender, Syncfusion.Maui.Inputs.SelectionChangedEventArgs e)
	{
		if (gantt != null && connectorWidth?.SelectedItem is string value)
		{
			if (int.TryParse(value, out var width))
			{
				gantt.ConnectorLineWidth = width;
			}
		}
	}
}
