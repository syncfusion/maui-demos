using SampleBrowser.Maui.Base;
using Syncfusion.Maui.SurfaceChart;

namespace SampleBrowser.Maui.SurfaceChart.SfSurfaceChart;

public partial class Surface : SampleView
{
    public Surface()
    {
        InitializeComponent();
    }

    private void ChartType_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (sender is not Picker picker || picker.SelectedItem is not string selectedType)
        {
            return;
        }

        surfaceChart.Type = selectedType switch
        {
            "Wireframe Surface" => SurfaceType.WireframeSurface,
            "Surface" => SurfaceType.Surface,
            _ => SurfaceType.WireframeSurface
        };
    }
}
