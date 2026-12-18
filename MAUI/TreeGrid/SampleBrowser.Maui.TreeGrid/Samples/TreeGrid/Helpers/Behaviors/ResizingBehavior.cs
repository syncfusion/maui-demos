using SampleBrowser.Maui.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace SampleBrowser.Maui.TreeGrid
{
    public class ResizingBehavior : Behavior<SampleView>
    {
        private Syncfusion.Maui.Inputs.SfComboBox? comboBox;
        private Syncfusion.Maui.TreeGrid.SfTreeGrid? dataGrid;

        protected override void OnAttachedTo(SampleView bindable)
        {
            this.dataGrid = bindable.FindByName<Syncfusion.Maui.TreeGrid.SfTreeGrid>("treeGrid");
            this.comboBox = bindable.FindByName<Syncfusion.Maui.Inputs.SfComboBox>("resizeMode");

            this.comboBox?.SelectionChanged += ComboBox_SelectionChanged;

            base.OnAttachedTo(bindable);
        }

        private void ComboBox_SelectionChanged(object? sender, Syncfusion.Maui.Inputs.SelectionChangedEventArgs e)
        {
            if (this.dataGrid != null && this.comboBox != null)
            {
                if (this.comboBox.SelectedIndex == 0)
                {
                    this.dataGrid.ColumnResizeMode = Syncfusion.Maui.TreeGrid.TreeGridColumnResizeMode.OnTouchUp;
                }
                else if (this.comboBox.SelectedIndex == 1)
                {
                    this.dataGrid.ColumnResizeMode = Syncfusion.Maui.TreeGrid.TreeGridColumnResizeMode.OnMoved;
                }
            }
        }

        protected override void OnDetachingFrom(SampleView bindable)
        {
            this.comboBox?.SelectionChanged -= ComboBox_SelectionChanged;

            this.comboBox = null;
            this.dataGrid = null;

            base.OnDetachingFrom(bindable);
        }
    }
}
