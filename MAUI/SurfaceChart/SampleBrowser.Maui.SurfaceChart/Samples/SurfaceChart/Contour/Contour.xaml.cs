using SampleBrowser.Maui.Base;
using Syncfusion.Maui.SurfaceChart;

namespace SampleBrowser.Maui.SurfaceChart.SfSurfaceChart;

public partial class Contour : SampleView
{
    public Contour()
    {
        InitializeComponent();
    }

    private void ChartType_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (sender is Picker picker && picker.SelectedItem is SurfaceType selectedType)
        {
            contourChart.Type = selectedType;
        }
    }
}
