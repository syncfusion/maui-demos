using System.Collections.ObjectModel;
using Syncfusion.Maui.Charts;

namespace SampleBrowser.Maui.CartesianChart.SfCartesianChart
{
    public class ScaleBreakViewModel : BaseViewModel
    {
        private ScaleBreakPosition currentBreakPosition = ScaleBreakPosition.DataCount;
        private ScaleBreakLineType currentLineType = ScaleBreakLineType.StraightLine;

        public ObservableCollection<ChartDataModel> MarketCapData { get; set; }

        public Array BreakPositions { get; } = Enum.GetValues(typeof(ScaleBreakPosition));

        public Array LineTypes { get; } = Enum.GetValues(typeof(ScaleBreakLineType));

        public ScaleBreakPosition CurrentBreakPosition
        {
            get { return currentBreakPosition; }
            set
            {
                currentBreakPosition = value;
                OnPropertyChanged(nameof(CurrentBreakPosition));
            }
        }

        public ScaleBreakLineType CurrentLineType
        {
            get { return currentLineType; }
            set
            {
                currentLineType = value;
                OnPropertyChanged(nameof(CurrentLineType));
            }
        }

        public ScaleBreakViewModel()
        {
            MarketCapData = new ObservableCollection<ChartDataModel>()
            {
                new ChartDataModel("Apple", 3143.82),
                new ChartDataModel("Broadcom", 904.23),
                new ChartDataModel("Eli Lilly", 838.35),
                new ChartDataModel("IBM", 215.5),
                new ChartDataModel("Microsoft", 2913.01),
                new ChartDataModel("NVIDIA", 2708.64),
                new ChartDataModel("Sony", 147.94),
                new ChartDataModel("TCS", 148.98),
                new ChartDataModel("Tesla", 916.55),
                new ChartDataModel("Walmart", 762.32)
            };
        }
    }
}
