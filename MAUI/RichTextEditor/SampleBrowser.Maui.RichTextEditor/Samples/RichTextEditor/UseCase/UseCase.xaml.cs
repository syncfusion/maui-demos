using System.Collections.Specialized;
using SampleBrowser.Maui.Base;

namespace SampleBrowser.Maui.RichTextEditor.RichTextEditor;

public partial class UseCase : SampleView
{
    private UseCaseViewModel? _viewModel;

    public UseCase()
    {
        InitializeComponent();
        Unloaded += OnUnloaded;
    }

    // Measure the rendered DOM height so the WebView fits its content without an internal scrollbar.
    private async void OnAnswerWebViewNavigated(object? sender, WebNavigatedEventArgs e)
    {
        if (sender is not WebView webView || e.Result != WebNavigationResult.Success)
        {
            return;
        }

        const string script = "Math.ceil(document.body.getBoundingClientRect().height)";

        // Images may finish loading after navigation, so re-measure a few times.
        for (int attempt = 0; attempt < 4; attempt++)
        {
            var result = await webView.EvaluateJavaScriptAsync(script);

            if (double.TryParse(result?.Trim('"'), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var height)
                && height > 0 && Math.Abs(webView.HeightRequest - height) >= 1)
            {
                webView.HeightRequest = height;
            }

            await Task.Delay(300);
        }
    }

    private void OnUnloaded(object? sender, EventArgs e)
    {
        _viewModel?.Cleanup();
    }

    protected override void OnBindingContextChanged()
    {
        base.OnBindingContextChanged();
        if (_viewModel != null)
        {
            _viewModel.Answers.CollectionChanged -= OnAnswersCollectionChanged;
            _viewModel.Cleanup();
        }

        _viewModel = BindingContext as UseCaseViewModel;
        if (_viewModel != null)
        {
            _viewModel.Answers.CollectionChanged += OnAnswersCollectionChanged;
        }
    }

    private void OnAnswersCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action != NotifyCollectionChangedAction.Add)
        {
            return;
        }

        Dispatcher.Dispatch(async () =>
        {
            // Wait for the new answer to be laid out before scrolling to the end.
            await Task.Delay(100);
            await answersScrollView.ScrollToAsync(0, answersScrollView.ContentSize.Height, true);
        });
    }
}
