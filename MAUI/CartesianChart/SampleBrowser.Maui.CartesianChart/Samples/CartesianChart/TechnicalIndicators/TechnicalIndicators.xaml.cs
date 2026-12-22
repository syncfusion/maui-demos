using SampleBrowser.Maui.Base;
using Syncfusion.Maui.Charts;
using Syncfusion.Maui.Core;

namespace SampleBrowser.Maui.CartesianChart.SfCartesianChart
{
    public partial class TechnicalIndicators : SampleView
    {
        private const int AccDist = 0;
        private const int Atr = 1;
        private const int Bollinger = 2;
        private const int Ema = 3;
        private const int Macd = 4;
        private const int Momentum = 5;
        private const int Rsi = 6;
        private const int Sma = 7;
        private const int Stochastic = 8;
        private const int Tma = 9;

        private readonly TechnicalIndicatorsViewModel viewModel = new();
        private bool isUpdatingControls;

        // Configuration state
        private int period = 14;
        private int stdDev = 1;
        private int kPeriod = 3;
        private int dPeriod = 5;
        private int shortPeriod = 2;
        private int longPeriod = 5;
        private int trigger = 14;
        private int overBought = 70;
        private int overSold = 30;
        private Brush bandFill;

        public TechnicalIndicators()
        {
            InitializeComponent();

            chart.BindingContext = viewModel;
            candle.ItemsSource = viewModel.StockData;

            indicatorPicker.ItemsSource = viewModel.IndicatorTypes;
            valueTypePicker.ItemsSource = Enum.GetNames<IndicatorValueType>();
            valueTypePicker.SelectedItem = nameof(IndicatorValueType.Close);
            macdTypePicker.ItemsSource = Enum.GetNames<MACDType>();
            macdTypePicker.SelectedItem = nameof(MACDType.Both);

            indicatorPicker.SelectedIndex = AccDist;
            bandFill = new SolidColorBrush();

            bandFill.SetAppThemeColor(
                SolidColorBrush.ColorProperty,
                Color.FromArgb("#1A49454F"), // Light
                Color.FromArgb("#1ACAC4D0")); // Dark
        }

        private void OnChartTrackballCreated(object? sender, TrackballEventArgs e)
        {
            foreach (var pointInfo in e.TrackballPointsInfo)
            {
                if (pointInfo.Series == candle)
                {
                    pointInfo.Label = string.Empty;
                }
            }
        }

        private void OnIndicatorChanged(object? sender, EventArgs e)
        {
            if (indicatorPicker.SelectedIndex < 0)
            {
                return;
            }

            int type = indicatorPicker.SelectedIndex;
            ApplyDefaultsForIndicator(type);
            UpdateControlsVisibility(type);
            RebuildIndicator();
        }

        private void ApplyDefaultsForIndicator(int type)
        {
            isUpdatingControls = true;
            switch (type)
            {
                case Sma:
                case Ema:
                case Tma:
                    period = 14;
                    valueTypePicker.SelectedItem = nameof(IndicatorValueType.Close);
                    break;
                case Bollinger:
                    period = 14;
                    stdDev = 1;
                    break;
                case Rsi:
                    period = 14;
                    overBought = 70;
                    overSold = 30;
                    showZonesCheck.IsChecked = true;
                    break;
                case Macd:
                    shortPeriod = 2;
                    longPeriod = 5;
                    trigger = 14;
                    macdTypePicker.SelectedItem = nameof(MACDType.Both);
                    break;
                case Momentum:
                    period = 14;
                    break;
                case Stochastic:
                    kPeriod = 3;
                    dPeriod = 5;
                    period = 14;
                    overBought = 70;
                    overSold = 30;
                    showZonesCheck.IsChecked = true;
                    break;
                case Atr:
                    period = 14;
                    break;
                case AccDist:
                    break;
            }

            periodLabel.Text = period.ToString();
            stdDevLabel.Text = stdDev.ToString();
            kPeriodLabel.Text = kPeriod.ToString();
            dPeriodLabel.Text = dPeriod.ToString();
            shortPeriodLabel.Text = shortPeriod.ToString();
            longPeriodLabel.Text = longPeriod.ToString();
            triggerLabel.Text = trigger.ToString();
            overBoughtLabel.Text = overBought.ToString();
            overSoldLabel.Text = overSold.ToString();

            isUpdatingControls = false;
        }

        private void UpdateControlsVisibility(int type)
        {
            valueTypeRow.IsVisible = type is Sma or Ema or Tma;
            periodRow.IsVisible = type is Sma or Ema or Tma or Bollinger or Rsi or Momentum or Stochastic or Atr;
            stdDevRow.IsVisible = type == Bollinger;
            kPeriodRow.IsVisible = type == Stochastic;
            dPeriodRow.IsVisible = type == Stochastic;
            shortPeriodRow.IsVisible = type == Macd;
            longPeriodRow.IsVisible = type == Macd;
            triggerRow.IsVisible = type == Macd;
            macdTypeRow.IsVisible = type == Macd;
            overBoughtRow.IsVisible = type is Rsi or Stochastic;
            overSoldRow.IsVisible = type is Rsi or Stochastic;
            showZonesRow.IsVisible = type is Rsi or Stochastic;
        }

        private void RebuildIndicator()
        {
            chart.TechnicalIndicators.Clear();

            int type = indicatorPicker.SelectedIndex;
            if (type < 0)
            {
                return;
            }

            bool usesSecondaryAxis = type is Rsi or Macd or Momentum or Stochastic or Atr or AccDist;

            indicatorYAxis.IsVisible = usesSecondaryAxis;

            if (usesSecondaryAxis)
            {
                indicatorAxisTitle.Text = GetSecondaryAxisTitle(type);
                ConfigureSecondaryAxisRange(type);
            }

            var indicator = CreateIndicator(type, usesSecondaryAxis);
            if (indicator != null)
            {
                indicator.ShowTrackballLabel = true;
                indicator.TrackballLabelTemplate = (DataTemplate)chart.Resources["indicatorTrackballTemplate"];
                chart.TechnicalIndicators.Add(indicator);
            }
        }

        private static string GetSecondaryAxisTitle(int type) => type switch
        {
            Rsi => "RSI (0-100)",
            Macd => "MACD",
            Momentum => "Momentum",
            Stochastic => "%K / %D (0-100)",
            Atr => "ATR",
            AccDist => "A/D Volume",
            _ => "Indicator"
        };

        private void ConfigureSecondaryAxisRange(int type)
        {
            indicatorYAxis.ClearValue(NumericalAxis.MinimumProperty);
            indicatorYAxis.ClearValue(NumericalAxis.MaximumProperty);
            indicatorYAxis.ClearValue(NumericalAxis.IntervalProperty);

            switch (type)
            {
                case Rsi:
                case Stochastic:
                    indicatorYAxis.Minimum = 10;
                    indicatorYAxis.Maximum = 110;
                    indicatorYAxis.Interval = 20;
                    break;

                case Momentum:
                    indicatorYAxis.Minimum = 50;
                    indicatorYAxis.Maximum = 150;
                    indicatorYAxis.Interval = 25;
                    break;

                case AccDist:
                    indicatorYAxis.Minimum = -2500000;
                    indicatorYAxis.Maximum = 2500000;
                    indicatorYAxis.Interval = 1000000;
                    break;
                case Atr:
                    indicatorYAxis.Minimum = 2;
                    indicatorYAxis.Maximum = 8;
                    indicatorYAxis.Interval = 1;
                    break;
                case Macd:
                    indicatorYAxis.Minimum = -6;
                    indicatorYAxis.Maximum = 6;
                    indicatorYAxis.Interval = 2;
                    break;
            }
        }

        private FinancialTechnicalIndicator? CreateIndicator(int type, bool usesSecondaryAxis)
        {
            if (type == AccDist)
            {
                viewModel.PopulateVolumeForAccumulationDistribution();
            }
            else
            {
                viewModel.ResetVolume();
            }

            var data = viewModel.StockData;
            var valueType = ParseValueType();

            FinancialTechnicalIndicator? indicator = type switch
            {
                Sma => new SimpleAverageIndicator
                {
                    ItemsSource = data,
                    XBindingPath = nameof(ChartDataModel.Date),
                    Open = nameof(ChartDataModel.Value),
                    High = nameof(ChartDataModel.High),
                    Low = nameof(ChartDataModel.Low),
                    Close = nameof(ChartDataModel.Size),
                    Period = period,
                    ValueType = valueType,
                    Label = "SMA"
                },

                Ema => new ExponentialAverageIndicator
                {
                    ItemsSource = data,
                    XBindingPath = nameof(ChartDataModel.Date),
                    Open = nameof(ChartDataModel.Value),
                    High = nameof(ChartDataModel.High),
                    Low = nameof(ChartDataModel.Low),
                    Close = nameof(ChartDataModel.Size),
                    Period = period,
                    ValueType = valueType,
                    Label = "EMA"
                },

                Tma => new TriangularAverageIndicator
                {
                    ItemsSource = data,
                    XBindingPath = nameof(ChartDataModel.Date),
                    Open = nameof(ChartDataModel.Value),
                    High = nameof(ChartDataModel.High),
                    Low = nameof(ChartDataModel.Low),
                    Close = nameof(ChartDataModel.Size),
                    Period = period,
                    ValueType = valueType,
                    Label = "TMA"
                },

                Bollinger => new BollingerBandIndicator
                {
                    ItemsSource = data,
                    XBindingPath = nameof(ChartDataModel.Date),
                    Open = nameof(ChartDataModel.Value),
                    High = nameof(ChartDataModel.High),
                    Low = nameof(ChartDataModel.Low),
                    Close = nameof(ChartDataModel.Size),
                    BandFill = bandFill,
                    Period = period,
                    StandardDeviation = stdDev,
                    Label = "Bollinger"
                },

                Rsi => new RSITechnicalIndicator
                {
                    ItemsSource = data,
                    XBindingPath = nameof(ChartDataModel.Date),
                    Open = nameof(ChartDataModel.Value),
                    High = nameof(ChartDataModel.High),
                    Low = nameof(ChartDataModel.Low),
                    Close = nameof(ChartDataModel.Size),
                    Period = period,
                    OverBought = overBought,
                    OverSold = overSold,
                    ShowZones = showZonesCheck.IsChecked,
                    Label = "RSI"
                },

                Macd => new MACDTechnicalIndicator
                {
                    ItemsSource = data,
                    XBindingPath = nameof(ChartDataModel.Date),
                    Open = nameof(ChartDataModel.Value),
                    High = nameof(ChartDataModel.High),
                    Low = nameof(ChartDataModel.Low),
                    Close = nameof(ChartDataModel.Size),
                    ShortPeriod = shortPeriod,
                    LongPeriod = longPeriod,
                    Period = trigger,
                    Type = ParseMACDType(),
                    Label = "MACD"
                },

                Momentum => new MomentumTechnicalIndicator
                {
                    ItemsSource = data,
                    XBindingPath = nameof(ChartDataModel.Date),
                    Open = nameof(ChartDataModel.Value),
                    High = nameof(ChartDataModel.High),
                    Low = nameof(ChartDataModel.Low),
                    Close = nameof(ChartDataModel.Size),
                    Period = period,
                    Label = "Momentum"
                },

                Stochastic => new StochasticTechnicalIndicator
                {
                    ItemsSource = data,
                    XBindingPath = nameof(ChartDataModel.Date),
                    Open = nameof(ChartDataModel.Value),
                    High = nameof(ChartDataModel.High),
                    Low = nameof(ChartDataModel.Low),
                    Close = nameof(ChartDataModel.Size),
                    KPeriod = kPeriod,
                    DPeriod = dPeriod,
                    Period = period,
                    OverBought = overBought,
                    OverSold = overSold,
                    ShowZones = showZonesCheck.IsChecked,
                    Label = "Stochastic"
                },

                Atr => new AverageTrueRangeIndicator
                {
                    ItemsSource = data,
                    XBindingPath = nameof(ChartDataModel.Date),
                    Open = nameof(ChartDataModel.Value),
                    High = nameof(ChartDataModel.High),
                    Low = nameof(ChartDataModel.Low),
                    Close = nameof(ChartDataModel.Size),
                    Period = period,
                    Label = "ATR"
                },

                AccDist => new AccumulationDistributionIndicator
                {
                    ItemsSource = data,
                    XBindingPath = nameof(ChartDataModel.Date),
                    Open = nameof(ChartDataModel.Value),
                    High = nameof(ChartDataModel.High),
                    Low = nameof(ChartDataModel.Low),
                    Close = nameof(ChartDataModel.Size),
                    Volume = nameof(ChartDataModel.Volume),
                    Label = "Acc/Dist"
                },

                _ => null
            };

            if (indicator != null)
            {
                if (usesSecondaryAxis)
                {
                    indicator.YAxisName = "indicatorAxis";
                }

                // Default stroke width and color for primary indicator line
                if (indicator is not BollingerBandIndicator && indicator is not StochasticTechnicalIndicator)
                {
                    indicator.StrokeWidth = 2;
                    indicator.Stroke = new SolidColorBrush(Color.FromArgb("#3068F7"));
                }
            }

            return indicator;
        }


        private IndicatorValueType ParseValueType()
        {
            if (valueTypePicker.SelectedItem is string name &&
                Enum.TryParse<IndicatorValueType>(name, out var val))
            {
                return val;
            }

            return IndicatorValueType.Close;
        }

        private MACDType ParseMACDType()
        {
            if (macdTypePicker.SelectedItem is string name &&
                Enum.TryParse<MACDType>(name, out var val))
            {
                return val;
            }

            return MACDType.Both;
        }

        private void OnPeriodDecrement(object? sender, EventArgs e)
        {
            if (period > 0)
            {
                period--;
                periodLabel.Text = period.ToString();
                RebuildIndicator();
            }
        }

        private void OnPeriodIncrement(object? sender, EventArgs e)
        {
            if (period < 50)
            {
                period++;
                periodLabel.Text = period.ToString();
                RebuildIndicator();
            }
        }

        private void OnStdDevDecrement(object? sender, EventArgs e)
        {
            if (stdDev > 0)
            {
                stdDev--;
                stdDevLabel.Text = stdDev.ToString();
                RebuildIndicator();
            }
        }

        private void OnStdDevIncrement(object? sender, EventArgs e)
        {
            if (stdDev < 5)
            {
                stdDev++;
                stdDevLabel.Text = stdDev.ToString();
                RebuildIndicator();
            }
        }

        private void OnKPeriodDecrement(object? sender, EventArgs e)
        {
            if (kPeriod > 0)
            {
                kPeriod--;
                kPeriodLabel.Text = kPeriod.ToString();
                RebuildIndicator();
            }
        }

        private void OnKPeriodIncrement(object? sender, EventArgs e)
        {
            if (kPeriod < 15)
            {
                kPeriod++;
                kPeriodLabel.Text = kPeriod.ToString();
                RebuildIndicator();
            }
        }

        private void OnDPeriodDecrement(object? sender, EventArgs e)
        {
            if (dPeriod > 0)
            {
                dPeriod--;
                dPeriodLabel.Text = dPeriod.ToString();
                RebuildIndicator();
            }
        }

        private void OnDPeriodIncrement(object? sender, EventArgs e)
        {
            if (dPeriod < 15)
            {
                dPeriod++;
                dPeriodLabel.Text = dPeriod.ToString();
                RebuildIndicator();
            }
        }

        private void OnShortPeriodDecrement(object? sender, EventArgs e)
        {
            if (shortPeriod > 0)
            {
                shortPeriod--;
                shortPeriodLabel.Text = shortPeriod.ToString();
                RebuildIndicator();
            }
        }

        private void OnShortPeriodIncrement(object? sender, EventArgs e)
        {
            if (shortPeriod < longPeriod - 1)
            {
                shortPeriod++;
                shortPeriodLabel.Text = shortPeriod.ToString();
                RebuildIndicator();
            }
        }

        private void OnLongPeriodDecrement(object? sender, EventArgs e)
        {
            if (longPeriod > shortPeriod + 1)
            {
                longPeriod--;
                longPeriodLabel.Text = longPeriod.ToString();
                RebuildIndicator();
            }
        }

        private void OnLongPeriodIncrement(object? sender, EventArgs e)
        {
            if (longPeriod < 45)
            {
                longPeriod++;
                longPeriodLabel.Text = longPeriod.ToString();
                RebuildIndicator();
            }
        }

        private void OnTriggerDecrement(object? sender, EventArgs e)
        {
            if (trigger > 0)
            {
                trigger--;
                triggerLabel.Text = trigger.ToString();
                RebuildIndicator();
            }
        }

        private void OnTriggerIncrement(object? sender, EventArgs e)
        {
            if (trigger < 20)
            {
                trigger++;
                triggerLabel.Text = trigger.ToString();
                RebuildIndicator();
            }
        }

        private void OnOverBoughtDecrement(object? sender, EventArgs e)
        {
            if (overBought > overSold + 10)
            {
                overBought -= 5;
                overBoughtLabel.Text = overBought.ToString();
                RebuildIndicator();
            }
        }

        private void OnOverBoughtIncrement(object? sender, EventArgs e)
        {
            if (overBought < 95)
            {
                overBought += 5;
                overBoughtLabel.Text = overBought.ToString();
                RebuildIndicator();
            }
        }

        private void OnOverSoldDecrement(object? sender, EventArgs e)
        {
            if (overSold > 5)
            {
                overSold -= 5;
                overSoldLabel.Text = overSold.ToString();
                RebuildIndicator();
            }
        }

        private void OnOverSoldIncrement(object? sender, EventArgs e)
        {
            if (overSold < overBought - 10)
            {
                overSold += 5;
                overSoldLabel.Text = overSold.ToString();
                RebuildIndicator();
            }
        }

        private void OnValueTypeChanged(object? sender, EventArgs e)
        {
            if (!isUpdatingControls)
            {
                RebuildIndicator();
            }
        }

        private void OnMACDTypeChanged(object? sender, EventArgs e)
        {
            if (!isUpdatingControls)
            {
                RebuildIndicator();
            }
        }

        private void OnShowZonesChanged(object? sender, CheckedChangedEventArgs e)
        {
            if (!isUpdatingControls)
            {
                RebuildIndicator();
            }
        }

        private void ChartLegend_LegendItemCreated(object? sender, LegendItemEventArgs e)
        {
            // HiLoOpenCloseSeries icon is red; technical indicator icons are blue.
            var legend = e.LegendItem as LegendItem;
            legend?.IconBrush = new SolidColorBrush(legend.Source is FinancialTechnicalIndicator ? Color.FromArgb("#2196F3") : Color.FromArgb("#C15146"));
        }

        private void IndicatorYAxis_LabelCreated(object? sender, ChartAxisLabelEventArgs e)
        {
            if (indicatorPicker.SelectedIndex == AccDist)
            {
                e.Label = $"{e.Position / 1000000:0.##}M";
            }
        }
    }
}