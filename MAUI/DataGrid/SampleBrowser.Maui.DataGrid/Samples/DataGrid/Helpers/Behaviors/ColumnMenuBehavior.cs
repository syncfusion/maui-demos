using SampleBrowser.Maui.Base;
using Syncfusion.Maui.DataGrid;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace SampleBrowser.Maui.DataGrid
{
    public class ColumnMenuBehavior : Behavior<SampleView>
    {

        #region Fields

        private Syncfusion.Maui.DataGrid.SfDataGrid? datagrid;

        #endregion

        #region Commands

        public ICommand? SortAscendingCommand { get; set; }
        public ICommand? SortDescendingCommand { get; set; }
        public ICommand? ClearSortingCommand { get; set; }
        public ICommand? GroupingCommand { get; set; }

        #endregion

        #region Overrides

        protected override void OnAttachedTo(SampleView bindable)
        {
            datagrid = bindable.FindByName<Syncfusion.Maui.DataGrid.SfDataGrid?>("dataGrid");

            InitializeCommands();

            InitializeContextMenus();

            base.OnAttachedTo(bindable);
        }

        protected override void OnDetachingFrom(SampleView bindable)
        {
            datagrid = null;

            base.OnDetachingFrom(bindable);
        }

        #endregion

        #region Private Methods

        void InitializeCommands()
        {
            SortAscendingCommand = new Command(SortAscending);
            SortDescendingCommand = new Command(SortDescending);
            ClearSortingCommand = new Command(ClearSorting);
            GroupingCommand = new Command(GroupingExecute);
        }

        void InitializeContextMenus()
        {
            if (datagrid != null)
            {
                var columnMenuItems = new Syncfusion.Maui.DataGrid.MenuItemCollection
                {
                    new Syncfusion.Maui.DataGrid.MenuItem
                    {
                        Text = "Sort Ascending",
                        Command = SortAscendingCommand,
                        Icon = new Label
                        {
                            Text = "\ue710",
                            HeightRequest = 25,
                            FontSize = 14,
                            FontFamily = "MauiSampleFontIcon",
                            HorizontalTextAlignment = TextAlignment.Center,
                            VerticalTextAlignment = TextAlignment.Center
                        }
                    },
                    new Syncfusion.Maui.DataGrid.MenuItem
                    {
                        Text = "Sort Descending",
                        Command = SortDescendingCommand,
                        Icon = new Label
                        {
                            Text = "\ue711",
                            HeightRequest = 25,
                            FontSize = 14,
                            FontFamily = "MauiSampleFontIcon",
                            HorizontalTextAlignment = TextAlignment.Center,
                            VerticalTextAlignment = TextAlignment.Center
                        }
                    },
                    new Syncfusion.Maui.DataGrid.MenuItem
                    {
                        Text = "Clear Sorting",
                        Command = ClearSortingCommand,
                        Icon = new Label
                        {
                            Text = "\ue71A",
                            HeightRequest = 25,
                            FontSize = 14,
                            FontFamily = "MauiSampleFontIcon",
                            HorizontalTextAlignment = TextAlignment.Center,
                            VerticalTextAlignment = TextAlignment.Center
                        }
                    },
                    new Syncfusion.Maui.DataGrid.MenuItem
                    {
                        Text = "Grouping",
                        Command = GroupingCommand,
                        Icon = new Label
                        {
                            Text="\ue74e",
                            HeightRequest = 25,
                            FontSize = 14,
                            FontFamily = "MauiSampleFontIcon",
                            HorizontalTextAlignment = TextAlignment.Center,
                            VerticalTextAlignment = TextAlignment.Center
                        }
                    }
                };

                datagrid.ColumnMenuItems = columnMenuItems;

            }
        }

        private void SortAscending(object obj)
        {
            if (obj is HeaderContextInfo context && context.Column != null && context.DataGrid != null)
            {
                context.DataGrid.SortColumnDescriptions.Clear();
                context.DataGrid.SortColumnDescriptions.Add(new SortColumnDescription { ColumnName = context.Column.MappingName });
            }
        }

        private void SortDescending(object obj)
        {
            if (obj is HeaderContextInfo context && context.Column != null && context.DataGrid != null)
            {
                context.DataGrid.SortColumnDescriptions.Clear();
                context.DataGrid.SortColumnDescriptions.Add(new SortColumnDescription
                {
                    ColumnName = context.Column.MappingName,
                    SortDirection = System.ComponentModel.ListSortDirection.Descending
                });
            }
        }

        private void ClearSorting(object obj)
        {
            if (obj is HeaderContextInfo context && context.DataGrid != null)
            {
                if(context.Column?.MappingName == context.DataGrid.SortColumnDescriptions.FirstOrDefault()?.ColumnName)
                {
                    context.DataGrid.SortColumnDescriptions.Clear();
                }
               
            }
        }

        private void GroupingExecute(object obj)
        {
            if (obj is HeaderContextInfo context && context.Column != null && context.DataGrid != null)
            {
                context.DataGrid.GroupColumnDescriptions.Clear();
                context.DataGrid.GroupColumnDescriptions.Add(new GroupColumnDescription
                {
                    ColumnName = context.Column.MappingName,
                });
            }
        }

        #endregion
    }
}
