using System.Collections.Specialized;
using SampleBrowser.Maui.Base;
namespace SampleBrowser.Maui.RichTextEditor.RichTextEditor;

public partial class BottomToolbar : SampleView
{
    private BottomToolbarViewModel? _viewModel;

    public BottomToolbar()
    {
        InitializeComponent();
        if (DeviceInfo.Idiom == DeviceIdiom.Phone)
        {
            editorRow.Height = new GridLength(150);
        }
    }

#if ANDROID
    private Android.Views.View? _decorView;
    private bool _keyboardVisible;

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        if (DeviceInfo.Idiom != DeviceIdiom.Phone)
        {
            return;
        }

        if (Handler != null)
        {
            _decorView = Platform.CurrentActivity?.Window?.DecorView;
            var observer = _decorView?.ViewTreeObserver;
            if (observer != null)
            {
                observer.GlobalLayout += OnGlobalLayout;
            }
        }
        else if (_decorView != null)
        {
            var observer = _decorView.ViewTreeObserver;
            if (observer != null)
            {
                observer.GlobalLayout -= OnGlobalLayout;
            }
            _decorView = null;
        }
    }

    // The window is still resizing while the keyboard animates, so the star rows can be measured with a
    // stale height and leave a gap above the keyboard. Measure again once the animation has settled.
    private void RefreshLayoutAfterKeyboardAnimation()
    {
        Dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(250), () =>
        {
            if (_keyboardVisible && chatEditor.IsFocused)
            {
                ApplyKeyboardLayout();
            }

            pageGrid.InvalidateMeasure();
            chatEditor.InvalidateMeasure();
        });
    }

    // The keyboard can be dismissed (for example with the back button) while the editor keeps focus,
    // so Unfocused never fires. The IME inset tells whether the keyboard is really open.
    private void OnGlobalLayout(object? sender, EventArgs e)
    {
        if (_decorView == null)
        {
            return;
        }

        var insets = AndroidX.Core.View.ViewCompat.GetRootWindowInsets(_decorView);
        bool visible = insets != null && insets.IsVisible(AndroidX.Core.View.WindowInsetsCompat.Type.Ime());
        if (visible == _keyboardVisible)
        {
            return;
        }

        _keyboardVisible = visible;
        RefreshLayoutAfterKeyboardAnimation();
        if (visible && chatEditor.IsFocused)
        {
            ApplyKeyboardLayout();
        }
        else if (!visible)
        {
            ApplyNormalLayout();
        }
    }
#endif

    protected override void OnBindingContextChanged()
    {
        base.OnBindingContextChanged();
        if (_viewModel != null)
        {
            _viewModel.Messages.CollectionChanged -= OnMessagesCollectionChanged;
        }

        _viewModel = BindingContext as BottomToolbarViewModel;
        if (_viewModel != null)
        {
            _viewModel.Messages.CollectionChanged += OnMessagesCollectionChanged;
        }
    }

    private void OnMessagesCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Add && e.NewItems != null && e.NewItems.Count > 0)
        {
            var latestItem = e.NewItems[^1];
            if (latestItem != null)
            {
                Dispatcher.Dispatch(async () =>
                {
                    await Task.Delay(50);
                    messageList.ScrollTo(latestItem, ScrollToPosition.End, true);
                });
            }
        }
    }

    private void OnEditorFocused(object? sender, EventArgs e)
    {
        if (DeviceInfo.Idiom != DeviceIdiom.Phone)
        {
            return;
        }

        ApplyKeyboardLayout();
    }

    private void ApplyKeyboardLayout()
    {
        messagesRow.Height = 220;

        editorRow.Height = new GridLength(1, GridUnitType.Star);

        // Keep the actions visible above the keyboard by pinning them to the top of the composer.
        actionButtons.VerticalOptions = LayoutOptions.Start;
        actionButtons.Margin = new Thickness(0, 6, 14, 0);
    }

    private void OnEditorUnfocused(object? sender, EventArgs e)
    {
        if (DeviceInfo.Idiom != DeviceIdiom.Phone)
        {
            return;
        }

        ApplyNormalLayout();
    }

    private void ApplyNormalLayout()
    {
        messagesRow.Height = new GridLength(1, GridUnitType.Star);

        editorRow.Height = new GridLength(150);

        actionButtons.VerticalOptions = LayoutOptions.End;
        actionButtons.Margin = new Thickness(0, 0, 14, 60);
    }

    private static void SetHover(object? sender, bool value)
    {
        if ((sender as BindableObject)?.BindingContext is ChatMessage message)
        {
            message.IsHovered = value;
        }
    }

    private void OnMessagePointerEntered(object? sender, PointerEventArgs e) => SetHover(sender, true);

    private void OnMessagePointerExited(object? sender, PointerEventArgs e) => SetHover(sender, false);

    // Touch devices have no hover, so a tap toggles the popup instead.
    private void OnMessageTapped(object? sender, TappedEventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is ChatMessage message)
        {
            message.IsHovered = !message.IsHovered;
        }
    }
}
