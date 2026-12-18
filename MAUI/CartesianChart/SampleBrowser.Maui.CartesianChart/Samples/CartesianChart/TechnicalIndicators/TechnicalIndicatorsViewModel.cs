using System.Collections.ObjectModel;

namespace SampleBrowser.Maui.CartesianChart.SfCartesianChart
{
    public class TechnicalIndicatorsViewModel : BaseViewModel
    {
        public ObservableCollection<ChartDataModel> StockData { get; }

        public string[] IndicatorTypes { get; } = new[]
        {   
            "A/D", "ATR", "BB", "EMA", "MACD", "Momentum", "RSI", "SMA", "Stochastic", "TMA"
        };

        public TechnicalIndicatorsViewModel()
        {
            StockData = new ObservableCollection<ChartDataModel>
            {
                new ChartDataModel(new DateTime(2016, 1, 1), 105.85, 96.43, 102.61, 96.96),
                new ChartDataModel(new DateTime(2016, 1, 2), 101.19, 95.36, 98.97, 97.13),
                new ChartDataModel(new DateTime(2016, 1, 3), 101.46, 93.42, 98.41, 101.42),
                new ChartDataModel(new DateTime(2016, 1, 4), 101.53, 92.39, 101.52, 97.34),
                new ChartDataModel(new DateTime(2016, 2, 5), 97.83, 93.69, 96.47, 94.02),
                new ChartDataModel(new DateTime(2016, 2, 6), 96.35, 92.59, 93.13, 93.99),
                new ChartDataModel(new DateTime(2016, 2, 7), 98.89, 94.61, 95.02, 96.04),
                new ChartDataModel(new DateTime(2016, 2, 8), 98.024, 93.32, 96.31, 96.91),
                new ChartDataModel(new DateTime(2016, 3, 9), 103.75, 96.65, 96.86, 103.01),
                new ChartDataModel(new DateTime(2016, 3, 10), 102.83, 100.15, 102.39, 102.26),
                new ChartDataModel(new DateTime(2016, 3, 11), 106.5, 101.78, 101.91, 105.92),
                new ChartDataModel(new DateTime(2016, 3, 12), 107.65, 104.89, 105.93, 105.67),
                new ChartDataModel(new DateTime(2016, 4, 13), 110.42, 104.88, 106, 109.99),
                new ChartDataModel(new DateTime(2016, 4, 14), 112.19, 108.121, 110.42, 108.66),
                new ChartDataModel(new DateTime(2016, 4, 15), 112.39, 108.66, 108.97, 109.85),
                new ChartDataModel(new DateTime(2016, 4, 16), 108.95, 104.62, 108.89, 105.68),
                new ChartDataModel(new DateTime(2016, 5, 17), 105.65, 92.51, 105, 93.74),
                new ChartDataModel(new DateTime(2016, 5, 18), 95.9, 91.85, 93.965, 92.72),
                new ChartDataModel(new DateTime(2016, 5, 19), 93.77, 89.47, 93, 90.52),
                new ChartDataModel(new DateTime(2016, 5, 20), 95.43, 91.65, 92.39, 95.22),
                new ChartDataModel(new DateTime(2016, 6, 21), 100.73, 95.67, 95.87, 100.35),
                new ChartDataModel(new DateTime(2016, 6, 22), 100.4, 96.63, 99.6, 97.92),
                new ChartDataModel(new DateTime(2016, 6, 23), 101.89, 97.55, 97.99, 98.83),
                new ChartDataModel(new DateTime(2016, 6, 24), 99.12, 95.3, 98.69, 95.33),
                new ChartDataModel(new DateTime(2016, 7, 25), 96.89, 92.65, 96, 93.4),
                new ChartDataModel(new DateTime(2016, 7, 26), 96.465, 91.5, 93, 95.89),
                new ChartDataModel(new DateTime(2016, 7, 27), 96.89, 94.37, 95.39, 96.68),
                new ChartDataModel(new DateTime(2016, 7, 28), 99.3, 96.73, 96.75, 98.78),
                new ChartDataModel(new DateTime(2016, 8, 30), 104.55, 96.42, 98.25, 104.21),
                new ChartDataModel(new DateTime(2016, 8, 1), 107.65, 104, 104.41, 107.48),
                new ChartDataModel(new DateTime(2016, 8, 2), 108.94, 107.16, 107.52, 108.18),
                new ChartDataModel(new DateTime(2016, 8, 3), 110.23, 108.08, 108.14, 109.36),
                new ChartDataModel(new DateTime(2016, 9, 4), 109.32, 106.31, 108.86, 106.94),
                new ChartDataModel(new DateTime(2016, 9, 5), 108, 105.5, 106.62, 107.73),
                new ChartDataModel(new DateTime(2016, 9, 6), 108.76, 103.13, 107.9, 103.13),
                new ChartDataModel(new DateTime(2016, 9, 7), 116.13, 102.53, 102.53, 114.92),
                new ChartDataModel(new DateTime(2016, 10, 8), 116.18, 111.55, 115.19, 112.71),
                new ChartDataModel(new DateTime(2016, 10, 9), 114.64, 111.55, 111.64, 113.05),
                new ChartDataModel(new DateTime(2016, 10, 10), 114.56, 112.28, 112.71, 114.06),
                new ChartDataModel(new DateTime(2016, 10, 11), 118.69, 114.72, 115.02, 117.63),
                new ChartDataModel(new DateTime(2016, 11, 12), 118.21, 113.8, 117.33, 116.6),
                new ChartDataModel(new DateTime(2016, 11, 13), 118.36, 113.31, 117.1, 113.72),
                new ChartDataModel(new DateTime(2016, 11, 14), 114.23, 108.11, 113.65, 108.84),
                new ChartDataModel(new DateTime(2016, 11, 15), 111.72, 105.83, 110.08, 108.43),
                new ChartDataModel(new DateTime(2016, 12, 16), 110.54, 104.08, 107.71, 110.06),
            };
        }

        public void PopulateVolumeForAccumulationDistribution()
        {
            var random = new Random(2000);
            foreach (var item in StockData)
            {
                double activity = ((item.High - item.Low) + Math.Abs(item.Size - item.Value)) / (item.Value > 0 ? item.Value : 1.0);
                item.Volume = Math.Round(250_000 * (1 + activity * 20) * (0.8 + random.NextDouble() * 0.4));
            }
        }

        public void ResetVolume()
        {
            foreach (var item in StockData)
            {
                item.Volume = 0;
            }
        }
    }
}