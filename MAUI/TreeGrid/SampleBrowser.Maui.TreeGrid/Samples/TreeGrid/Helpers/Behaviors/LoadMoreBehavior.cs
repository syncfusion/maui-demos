using SampleBrowser.Maui.Base;
using Syncfusion.Maui.Inputs;
using Syncfusion.Maui.TreeGrid;
using System;
using System.Collections.Generic;
using System.Text;

namespace SampleBrowser.Maui.TreeGrid
{
    internal class LoadMoreBehavior : Behavior<SampleView>
    {
        private Syncfusion.Maui.TreeGrid.SfTreeGrid? treeGrid;
        private Syncfusion.Maui.Inputs.SfComboBox? comboBox;
        private LoadMoreViewModel? viewModel;

        protected override void OnAttachedTo(SampleView bindable)
        {
            base.OnAttachedTo(bindable);

            this.treeGrid =
                bindable.FindByName<Syncfusion.Maui.TreeGrid.SfTreeGrid>("treeGrid");

            this.viewModel =
                bindable.BindingContext as LoadMoreViewModel;

            this.InitializeLoadMoreCommand();

            this.comboBox =
                bindable.FindByName<Syncfusion.Maui.Inputs.SfComboBox>("comboBox");

            if (this.comboBox != null)
            {
                this.comboBox.SelectionChanged +=
                    this.SelectionPicker_SelectedIndexChanged;
            }

            var button =
                this.treeGrid?.LoadMoreView?.Children
                    .OfType<Button>()
                    .FirstOrDefault();

            if (button != null)
            {
                button.FontAttributes = FontAttributes.Bold;
            }
        }

        protected override void OnDetachingFrom(SampleView bindable)
        {
            if (this.comboBox != null)
            {
                this.comboBox.SelectionChanged -=
                    this.SelectionPicker_SelectedIndexChanged;
            }

            this.treeGrid = null;
            this.comboBox = null;
            this.viewModel = null;

            base.OnDetachingFrom(bindable);
        }

        private void InitializeLoadMoreCommand()
        {
            if (this.treeGrid != null)
            {
                this.treeGrid.LoadMoreCommand =
                    new Command(this.ExecuteLoadMoreCommand);
            }
        }

        private void SelectionPicker_SelectedIndexChanged(
            object? sender,
            EventArgs e)
        {
            switch (this.comboBox?.SelectedIndex)
            {
                case 0:
                    SetLoadMoreOption(TreeGridLoadMoreOption.Manual);
                    break;

                case 1:
                    SetLoadMoreOption(TreeGridLoadMoreOption.Auto);
                    break;
            }
        }

        private void SetLoadMoreOption(
            TreeGridLoadMoreOption loadMoreOption)
        {
            if (this.treeGrid != null &&
                this.treeGrid.LoadMoreOption != loadMoreOption)
            {
                this.treeGrid.LoadMoreOption = loadMoreOption;
            }
        }

        private async void ExecuteLoadMoreCommand()
        {
            try
            {
                if (this.treeGrid == null ||
                    this.viewModel == null)
                {
                    return;
                }

                this.treeGrid.IsBusy = true;

                await Task.Delay(TimeSpan.FromSeconds(2));

                this.viewModel.LoadMoreItems();

                this.treeGrid.View?.Refresh();

                this.treeGrid.IsBusy = false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);

                if (this.treeGrid != null)
                {
                    this.treeGrid.IsBusy = false;
                }
            }
        }
    }
}
