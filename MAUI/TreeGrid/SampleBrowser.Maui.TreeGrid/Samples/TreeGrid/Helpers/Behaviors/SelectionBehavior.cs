using SampleBrowser.Maui.Base;
using Syncfusion.Maui.TreeGrid;

namespace SampleBrowser.Maui.TreeGrid
{
    internal class SelectionBehavior : Behavior<SampleView>
    {
        private Syncfusion.Maui.TreeGrid.SfTreeGrid? treeGrid;
        private Syncfusion.Maui.Inputs.SfComboBox? comboBox;
        private Syncfusion.Maui.Inputs.SfComboBox? selectionUnitComboBox;

        protected override void OnAttachedTo(SampleView bindable)
        {
            treeGrid = bindable.FindByName<Syncfusion.Maui.TreeGrid.SfTreeGrid?>("treeGrid");
            this.comboBox = bindable.FindByName<Syncfusion.Maui.Inputs.SfComboBox>("comboBox");            
            this.selectionUnitComboBox = bindable.FindByName<Syncfusion.Maui.Inputs.SfComboBox>("selectionUnitComboBox");

            if (comboBox != null)
            {
                var items = new List<string> { "None", "Single", "SingleDeselect", "Multiple" };
                if (DeviceInfo.Platform == DevicePlatform.WinUI || DeviceInfo.Platform == DevicePlatform.MacCatalyst)
                    items.Add("Extended");

                comboBox.ItemsSource = items;
                comboBox.SelectedIndex = 3;
                comboBox.SelectionChanged += SelectionPicker_SelectedIndexChanged;
            }

            selectionUnitComboBox.SelectionChanged += SelectionPicker_SelectionUnitChanged;
            base.OnAttachedTo(bindable);
        }

        protected override void OnDetachingFrom(SampleView bindable)
        {
            comboBox!.SelectionChanged -= SelectionPicker_SelectedIndexChanged;
            selectionUnitComboBox?.SelectionChanged -= SelectionPicker_SelectionUnitChanged;

            treeGrid = null;
            comboBox = null;
            selectionUnitComboBox = null;
            base.OnDetachingFrom(bindable);
        }

        private void SelectionPicker_SelectedIndexChanged(object? sender, EventArgs e)
        {
            switch (this.comboBox!.SelectedIndex)
            {
                case 0:
                    SetTreeGridSelectionMode(TreeGridSelectionMode.None);
                    break;
                case 1:
                    SetTreeGridSelectionMode(TreeGridSelectionMode.Single);
                    break;
                case 2:
                    SetTreeGridSelectionMode(TreeGridSelectionMode.SingleDeselect);
                    break;
                case 3:
                    SetTreeGridSelectionMode(TreeGridSelectionMode.Multiple);
                    break;
                case 4:
                    SetTreeGridSelectionMode(TreeGridSelectionMode.Extended);
                    break;
            }
        }

        private void SetTreeGridSelectionMode(TreeGridSelectionMode TreeGridSelectionMode)
        {
            if (this.treeGrid != null && this.treeGrid.SelectionMode != TreeGridSelectionMode)
            {
                this.treeGrid.SelectionMode = TreeGridSelectionMode;
            }
        }

        private void SelectionPicker_SelectionUnitChanged(object? sender, EventArgs e)
        {
            if (this.treeGrid != null && this.selectionUnitComboBox != null)
            {
                if (this.selectionUnitComboBox.SelectedIndex == 0)
                {
                    treeGrid.SelectionUnit = Syncfusion.Maui.TreeGrid.TreeGridSelectionUnit.Row;
                }
                else
                {
                    treeGrid.SelectionUnit = Syncfusion.Maui.TreeGrid.TreeGridSelectionUnit.Cell;
                }
            }
        }
    }
}
