using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;

namespace SampleBrowser.Maui.TreeGrid.Samples.TreeGrid.Models
{
    public class OrderInfo
    {
        public int? OrderID { get; set; }

        public string? CustomerName { get; set; }

        public string? ProductName { get; set; }

        public string? Country { get; set; }

        public int Quantity { get; set; }

        public double TotalPrice { get; set; }

        public ObservableCollection<OrderInfo>? Children { get; set; }
    }

}
