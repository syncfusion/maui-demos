using SampleBrowser.Maui.Base;
using Syncfusion.Maui.TreeGrid;

namespace SampleBrowser.Maui.TreeGrid
{
    public class ColumnTypesBehavior : Behavior<SampleView>
    {
        private Syncfusion.Maui.TreeGrid.SfTreeGrid? treeGrid;

        protected override void OnAttachedTo(SampleView bindable)
        {
            this.treeGrid = bindable.FindByName<Syncfusion.Maui.TreeGrid.SfTreeGrid>("treeGrid");
            this.treeGrid.CurrentCellRequestNavigating += this.TreeGrid_CurrentCellRequestNavigating;
            base.OnAttachedTo(bindable);
        }

        protected override void OnDetachingFrom(SampleView bindable)
        {
            if (this.treeGrid != null)
            {
                this.treeGrid.CurrentCellRequestNavigating -= this.TreeGrid_CurrentCellRequestNavigating;
            }

            this.treeGrid = null;
            base.OnDetachingFrom(bindable);
        }

        private async void TreeGrid_CurrentCellRequestNavigating(object? sender, TreeGridCurrentCellRequestNavigatingEventArgs e)
        {
            if (string.IsNullOrEmpty(e.NavigateText))
            {
                return;
            }

            string address = "https://en.wikipedia.org/wiki/" + e.NavigateText;
            await Launcher.OpenAsync(new Uri(address));
        }
    }
}
