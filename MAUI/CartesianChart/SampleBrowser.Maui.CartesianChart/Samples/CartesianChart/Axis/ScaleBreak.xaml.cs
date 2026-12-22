using System.ComponentModel;
using SampleBrowser.Maui.Base;
using Syncfusion.Maui.Charts;

namespace SampleBrowser.Maui.CartesianChart.SfCartesianChart
{
    public partial class ScaleBreak : SampleView
    {
        private ScaleBreakViewModel? viewModel;
        private bool areBreaksHooked;

        public ScaleBreak()
        {
            InitializeComponent();

            // The default ScaleBreaks collection bypasses the property changed callback and stays
            // unhooked, so the XAML breaks are moved to a new collection to hook them to the axis.
            // Only then do LineType and BreakPosition changes relayout the axis.
            yAxis.ScaleBreaks = new ChartScaleBreakCollection() { scaleBreak1, scaleBreak2 };
            areBreaksHooked = true;
        }

        public override void OnAppearing()
        {
            base.OnAppearing();

            viewModel = BindingContext as ScaleBreakViewModel;
            if (viewModel != null)
            {
                viewModel.PropertyChanged += OnViewModelPropertyChanged;
                ApplyLineType();
                ApplyBreakPosition();
            }
        }

        public override void OnDisappearing()
        {
            base.OnDisappearing();
            if (viewModel != null)
            {
                viewModel.PropertyChanged -= OnViewModelPropertyChanged;
                viewModel = null;
            }

            scaleBreakChart.Handler?.DisconnectHandler();
        }

        private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ScaleBreakViewModel.CurrentLineType))
            {
                ApplyLineType();
            }
            else if (e.PropertyName == nameof(ScaleBreakViewModel.CurrentBreakPosition))
            {
                ApplyBreakPosition();
            }
        }

        private void ApplyLineType()
        {
            if (viewModel == null)
            {
                return;
            }

            scaleBreak1.LineType = viewModel.CurrentLineType;
            scaleBreak2.LineType = viewModel.CurrentLineType;
        }

        private void ApplyBreakPosition()
        {
            if (viewModel == null || !areBreaksHooked)
            {
                return;
            }

            yAxis.BreakPosition = viewModel.CurrentBreakPosition;

            // BreakPosition has no property changed callback in the axis, so the breaks are
            // re-added to the hooked collection to trigger a relayout and repaint.
            var scaleBreaks = new ChartAxisScaleBreak[] { scaleBreak1, scaleBreak2 };
            yAxis.ScaleBreaks.Clear();
            foreach (var scaleBreak in scaleBreaks)
            {
                yAxis.ScaleBreaks.Add(scaleBreak);
            }
        }
    }
}
