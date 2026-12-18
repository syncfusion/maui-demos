using SampleBrowser.Maui.Base;
using Syncfusion.Maui.TreeGrid;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Maui;

namespace SampleBrowser.Maui.TreeGrid
{
    public class DataBindingBehavior : Behavior<SampleView>
    {
        private Syncfusion.Maui.TreeGrid.SfTreeGrid? treegrid;

        private Syncfusion.Maui.Inputs.SfComboBox? comboBox;

        private EmployeeViewModel? employeeViewModel;
        private DynamicViewModel? dynamicViewModel;

        /// <summary>
        /// You can override this method to subscribe to AssociatedObject events and initialize properties.
        /// </summary>
        /// <param name="bindable">SampleView type of bindAble</param>
        protected override void OnAttachedTo(SampleView bindable)
        {
            this.treegrid = bindable.FindByName<Syncfusion.Maui.TreeGrid.SfTreeGrid>("treeGrid");
            this.comboBox = bindable.FindByName<Syncfusion.Maui.Inputs.SfComboBox>("comboBox");
            this.employeeViewModel = new EmployeeViewModel();
            this.dynamicViewModel = new DynamicViewModel();

            this.comboBox.SelectionChanged += this.SelectionPicker_SelectedIndexChanged!;
            this.SetItemsSource(this.comboBox.SelectedIndex == 1 ? 1 : 0);
            base.OnAttachedTo(bindable);
        }

        /// <summary>
        /// You can override this method while View was detached from window
        /// </summary>
        /// <param name="bindable">A sampleView type of bindAble</param>
        protected override void OnDetachingFrom(SampleView bindable)
        {
            this.comboBox!.SelectionChanged -= this.SelectionPicker_SelectedIndexChanged!;

            this.treegrid = null;
            this.comboBox = null;
            this.employeeViewModel = null;
            this.dynamicViewModel = null;
            base.OnDetachingFrom(bindable);
        }

        /// <summary>
        /// Triggers while selected Index was changed, used to set a Collection
        /// </summary>
        /// <param name="sender">OnSelectionChanged event sender</param>
        /// <param name="e">EventArgs e</param>
        private void SelectionPicker_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.treegrid == null || this.comboBox == null)
            {
                return;
            }

            int index = this.comboBox.SelectedIndex;
            if (index != 0 && index != 1)
            {
                return;
            }

            this.SetItemsSource(index);
        }

        /// <summary>
        /// Generates columns manually and sets the ItemsSource based on selected collection type.
        /// </summary>
        /// <param name="index">Selected index of collection type</param>
        private void SetItemsSource(int index)
        {
            if (this.treegrid == null)
            {
                return;
            }

            this.treegrid.ItemsSource = null;
            this.treegrid.Columns.Clear();
            this.treegrid.AutoGenerateColumnsMode = AutoGenerateColumnsMode.None;

            if (index == 0)
            {
                this.treegrid.AllowEditing = false;
                this.treegrid.ChildPropertyName = "ReportsTo";
                this.treegrid.ParentPropertyName = "ID";
                this.treegrid.SelfRelationRootValue = -1;
                this.treegrid.ExpanderColumn = "FirstName";
                this.treegrid.Columns.Add(new TreeGridTextColumn() { MappingName = "FirstName", HeaderText = "Name", ColumnWidthMode = TreeGridColumnWidthMode.Auto, MinimumWidth = 120 });
                this.treegrid.Columns.Add(new TreeGridTextColumn() { MappingName = "ID", HeaderText = "Employee ID", CellTextAlignment = TextAlignment.End, HeaderTextAlignment = TextAlignment.End, MinimumWidth = 120 });
                this.treegrid.Columns.Add(new TreeGridTextColumn() { MappingName = "Title", HeaderText = "Title", MinimumWidth = 120, CellTextAlignment = TextAlignment.Start, HeaderTextAlignment = TextAlignment.Start, ColumnWidthMode = TreeGridColumnWidthMode.Auto });
                this.treegrid.Columns.Add(new TreeGridTextColumn() { MappingName = "Date", HeaderText = "Joining Date", CellTextAlignment = TextAlignment.End, HeaderTextAlignment = TextAlignment.End, Format = "dd/MM/yyyy", MinimumWidth = 120});
                this.treegrid.Columns.Add(new TreeGridTextColumn() { MappingName = "City", HeaderText = "City", MinimumWidth = 120 });
                this.treegrid.Columns.Add(new TreeGridNumericColumn() { MappingName = "Salary", HeaderText = "Salary", MinimumWidth = 120, Format = "C0", CellTextAlignment = TextAlignment.End, HeaderTextAlignment = TextAlignment.End });
                this.treegrid.ItemsSource = this.employeeViewModel!.EmployeeList;
            }
            else
            {
                this.treegrid.AllowEditing = true;
                this.treegrid.ParentPropertyName = string.Empty;
                this.treegrid.SelfRelationRootValue = string.Empty;
                this.treegrid.ExpanderColumn = string.Empty;
                this.treegrid.ChildPropertyName = "[Children]";
                this.treegrid.Columns.Add(new TreeGridTextColumn() { MappingName = "[EmployeeID]", HeaderText = "Employee ID", ColumnWidthMode = TreeGridColumnWidthMode.Auto });
                this.treegrid.Columns.Add(new TreeGridTextColumn() { MappingName = "[EmployeeName]", HeaderText = "Name", ColumnWidthMode = TreeGridColumnWidthMode.Auto });
                this.treegrid.Columns.Add(new TreeGridTextColumn() { MappingName = "[JoiningDate]", HeaderText = "Joining Date", Format = "dd/MM/yyyy" });
                this.treegrid.Columns.Add(new TreeGridTextColumn() { MappingName = "[Designation]", HeaderText = "Designation", ColumnWidthMode = TreeGridColumnWidthMode.Auto });
                this.treegrid.Columns.Add(new TreeGridTextColumn() {MappingName = "[City]", HeaderText = "City"});
                this.treegrid.Columns.Add(new TreeGridTextColumn() { MappingName = "[Salary]", HeaderText = "Salary", ColumnWidthMode = TreeGridColumnWidthMode.Auto, Format = "$#,##0", CellTextAlignment = TextAlignment.End, HeaderTextAlignment = TextAlignment.End });
                this.treegrid.ItemsSource = this.dynamicViewModel!.EmployeeDetails;
            }
        }
    }
}