using System.Collections.ObjectModel;
namespace SampleBrowser.Maui.CartesianChart.SfCartesianChart
{
    public class StackedArea100ViewModel : BaseViewModel
    {
        public ObservableCollection<ChartDataModel> EmissionData { get; }
        public StackedArea100ViewModel()
        {
            EmissionData = GetEmissionData();
        }

        private ObservableCollection<ChartDataModel> GetEmissionData()
        {
            var rawData = new List<(string Year, double Canada, double Ethiopia, double Peru, double Mali)>
            {
                ("2014", 128, 96.8, 30.1, 21.1),
                ("2015", 127, 99.0, 30.0, 22.0),
                ("2016", 123, 102.0, 30.1, 24.0),
                ("2017", 125, 104.0, 30.1, 24.6),
                ("2018", 126, 106.0, 30.3, 25.4),
                ("2019", 125, 113.0, 30.5, 25.7),
                ("2020", 111, 118.0, 30.4, 26.8),
                ("2021", 115, 115.0, 30.9, 28.4),
                ("2022", 117, 116.0, 31.2, 27.6),
                ("2023", 119, 119.0, 31.4, 28.2),
                ("2024", 115, 119.0, 31.7, 29.0)
            };

            var data = new ObservableCollection<ChartDataModel>();

            foreach (var item in rawData)
            {
                double total = item.Canada + item.Ethiopia + item.Peru + item.Mali;

                data.Add(new ChartDataModel(
                    (int)Math.Round(item.Peru / total * 100),
                    (int)Math.Round(item.Canada / total * 100),
                    item.Year,
                    (int)Math.Round(item.Ethiopia / total * 100),
                    (int)Math.Round(item.Mali / total * 100)));
            }

            return data;
        }
    }
}