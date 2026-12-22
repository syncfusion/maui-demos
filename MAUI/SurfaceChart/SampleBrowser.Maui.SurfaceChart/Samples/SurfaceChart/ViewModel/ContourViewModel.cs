using System.Collections.ObjectModel;
using Syncfusion.Maui.SurfaceChart;

namespace SampleBrowser.Maui.SurfaceChart.SfSurfaceChart;

public class ContourViewModel : BaseViewModel
{
    public ObservableCollection<DataModel> TerrainData { get; }

    public ObservableCollection<SurfaceType> SurfaceChartTypes { get; }

    public ContourViewModel()
    {
        SurfaceChartTypes =
        [
            SurfaceType.Contour,
            SurfaceType.WireframeContour
        ];

        TerrainData = GenerateTerrainData();
    }

    private static ObservableCollection<DataModel> GenerateTerrainData()
    {
        ObservableCollection<DataModel> data = [];

        // 31 x 31 grid, 0 to 30 m in 1 m steps (961 points)
        for (double x = 0; x <= 30; x++)
        {
            for (double z = 0; z <= 30; z++)
            {
                double y =
                    12
                    + 6 * Math.Sin(x * 0.25)
                    + 5 * Math.Cos(z * 0.3)
                    + 8 * Math.Exp(-((x - 6) * (x - 6) + (z - 6) * (z - 6)) / 18.0)
                    + 7 * Math.Exp(-((x - 22) * (x - 22) + (z - 8) * (z - 8)) / 20.0)
                    - 7 * Math.Exp(-((x - 18) * (x - 18) + (z - 16) * (z - 16)) / 22.0)
                    + 6 * Math.Exp(-((x - 12) * (x - 12) + (z - 24) * (z - 24)) / 15.0);

                data.Add(new DataModel(x, Math.Round(y, 2), z));
            }
        }

        return data;
    }
}