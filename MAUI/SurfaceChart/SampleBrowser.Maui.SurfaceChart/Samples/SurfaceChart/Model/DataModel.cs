namespace SampleBrowser.Maui.SurfaceChart.SfSurfaceChart
{
    public class DataModel
    {
        public double X { get; set; }

        public double Y { get; set; }

        public double Z { get; set; }

        public DataModel(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }
    }
}