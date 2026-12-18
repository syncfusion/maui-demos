using SampleBrowser.Maui.Base;

namespace SampleBrowser.Maui.Diagram.SfDiagram;

public partial class MindMap : SampleView
{
    public MindMap()
    {
        InitializeComponent();
        sfDiagram.UserHandleTapped += OnUserHandleTapped;
    }

    private void OnUserHandleTapped(object? sender, Syncfusion.Maui.Diagram.UserHandleTappedEventArgs e)
    {
        if (BindingContext is MindMapViewModel viewModel && e.Data is MindMapItem item)
            viewModel.OnUserHandleTapped(e.Name, item);
    }
}
