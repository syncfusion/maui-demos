using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SampleBrowser.Maui.SurfaceChart.SfSurfaceChart
{
    public class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}