using SampleBrowser.Maui.Base;
using Syncfusion.Maui.Gantt;

namespace SampleBrowser.Maui.Gantt.SfGantt;

public class TimelineApiBehavior : Behavior<SampleView>
{
	Syncfusion.Maui.Gantt.SfGantt? gantt;
	Syncfusion.Maui.Inputs.SfComboBox? topTier;
	Syncfusion.Maui.Inputs.SfComboBox? bottomTier;

	protected override void OnAttachedTo(SampleView bindable)
	{
		base.OnAttachedTo(bindable);
		gantt = bindable.FindByName<Syncfusion.Maui.Gantt.SfGantt>("gantt");
		topTier = bindable.FindByName<Syncfusion.Maui.Inputs.SfComboBox>("topTier");
		topTier.SelectionChanged += OntopTierChanged;
		bottomTier = bindable.FindByName<Syncfusion.Maui.Inputs.SfComboBox>("bottomTier");
		bottomTier.SelectionChanged += OnbottomTierChanged;
	}

	protected override void OnDetachingFrom(SampleView bindable)
	{
		if (topTier != null)
		{
			topTier.SelectionChanged -= OntopTierChanged;
			topTier = null;
		}
		if (bottomTier != null)
		{
			bottomTier.SelectionChanged -= OnbottomTierChanged;
			bottomTier = null;
		}
		gantt = null;
		base.OnDetachingFrom(bindable);
	}

	void OntopTierChanged(object? sender, Syncfusion.Maui.Inputs.SelectionChangedEventArgs e)
	{
		if (gantt != null && topTier?.SelectedItem is string value)
		{
			SetTier(true, value);
		}
	}

	void OnbottomTierChanged(object? sender, Syncfusion.Maui.Inputs.SelectionChangedEventArgs e)
	{
		if (gantt != null && bottomTier?.SelectedItem is string value)
		{
			SetTier(false, value);
		}
	}

	void SetTier(bool top, string value)
	{
		if (gantt == null || !Enum.TryParse(value, out TimelineViewMode mode))
		{
			return;
		}

		var tier = top ? gantt.TimelineSettings.TopTier : gantt.TimelineSettings.BottomTier;
		tier.Mode = mode;
		tier.Format = null;

		// Rebuild the timeline with the new tier settings.
		var source = gantt.DataSource;
		gantt.DataSource = source;
	}
}
