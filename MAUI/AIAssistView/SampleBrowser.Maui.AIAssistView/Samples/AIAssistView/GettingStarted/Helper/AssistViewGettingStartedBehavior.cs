using SampleBrowser.Maui.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace SampleBrowser.Maui.AIAssistView.SfAIAssistView
{
    /// <summary>
    /// Provides behavior for the AI AssistView getting started sample.
    /// </summary>
    public class AssistViewGettingStartedBehavior : Behavior<SampleView>
    {
        #region Fields

        private Syncfusion.Maui.AIAssistView.SfAIAssistView? sfAIAssistView;
        private GettingStartedViewModel? viewModel;
        private Syncfusion.Maui.Inputs.SfComboBox? comboBox;

        #endregion

        /// <summary>
        /// Method will be called when the view is attached to window
        /// </summary>
        /// <param name="bindable">SampleView type of bindable parameter</param>
        protected override void OnAttachedTo(SampleView bindable)
        {
            base.OnAttachedTo(bindable);
            this.viewModel = bindable.FindByName<GettingStartedViewModel>("viewModel");
            this.sfAIAssistView = bindable.FindByName<Syncfusion.Maui.AIAssistView.SfAIAssistView>("sfAIAssistView");
            comboBox = bindable.FindByName<Syncfusion.Maui.Inputs.SfComboBox>("comboBox");
            this.viewModel.AssistView = this.sfAIAssistView;
            comboBox.SelectionChanged += PositionChangedPicker_SelectionChanged;
        }


        /// <summary>
        /// Triggers when selected Index was changed, used to set a Load More Behavior
        /// </summary>
        /// <param name="sender">OnSelectionChanged event sender</param>
        /// <param name="e">EventArgs e</param>
        private void PositionChangedPicker_SelectionChanged(object? sender, Syncfusion.Maui.Inputs.SelectionChangedEventArgs e)
        {
            if(this.sfAIAssistView == null)
            {
                return;
            }

            switch (this.comboBox!.SelectedIndex)
            {
                case 0:
                    this.sfAIAssistView.LoadingIndicatorType = Syncfusion.Maui.AIAssistView.LoadingIndicatorType.Dot;
                    break;
                case 1:
                    this.sfAIAssistView.LoadingIndicatorType = Syncfusion.Maui.AIAssistView.LoadingIndicatorType.Spinner;
                    break;
                case 2:
                    this.sfAIAssistView.LoadingIndicatorType = Syncfusion.Maui.AIAssistView.LoadingIndicatorType.Text;
                    break;
                case 3:
                    this.sfAIAssistView.LoadingIndicatorType = Syncfusion.Maui.AIAssistView.LoadingIndicatorType.TextWithIndicator;
                    break;
                case 4:
                    this.sfAIAssistView.LoadingIndicatorType = Syncfusion.Maui.AIAssistView.LoadingIndicatorType.Shimmer;
                    break;
            }
        }


        /// <summary>
        /// Method will be called when the view is detached from window
        /// </summary>
        /// <param name="bindable">SampleView type of bindable parameter</param>
        protected override void OnDetachingFrom(SampleView bindable)
        {
            this.viewModel!.AssistView = null!;
            this.viewModel = null;
            comboBox!.SelectionChanged -= PositionChangedPicker_SelectionChanged;
            comboBox = null;
            base.OnDetachingFrom(bindable);
        }
    }
}
