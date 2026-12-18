using SampleBrowser.Maui.Base;
using Syncfusion.Maui.Charts;
using MAUIPicker = Microsoft.Maui.Controls.Picker;

namespace SampleBrowser.Maui.PolarChart.SfPolarChart;

public partial class PolarStackingColumn : SampleView
{
    public PolarStackingColumn()
    {
        InitializeComponent();
    }

    public override void OnDisappearing()
    {
        base.OnDisappearing();
        Chart.Handler?.DisconnectHandler();
    }

    private void Angle_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (sender is not MAUIPicker picker || Chart is null)
            return;

        int selectedIndex = picker.SelectedIndex;
        if (selectedIndex == 0)
        {
            Chart.StartAngle = ChartPolarAngle.Rotate0;
        }
        else if (selectedIndex == 1)
        {
            Chart.StartAngle = ChartPolarAngle.Rotate90;
        }
        else if (selectedIndex == 2)
        {
            Chart.StartAngle = ChartPolarAngle.Rotate180;
        }
        else
        {
            Chart.StartAngle = ChartPolarAngle.Rotate270;
        }
    }

    private void GridLine_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (sender is not MAUIPicker picker || Chart is null)
            return;

        Chart.GridLineType = picker.SelectedIndex == 1 ? PolarChartGridLineType.Polygon : PolarChartGridLineType.Circle;
    }
}
