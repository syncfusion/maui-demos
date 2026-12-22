using System;
using System.Collections.Generic;
using System.Text;

namespace SampleBrowser.Maui.TreeGrid
{
    using SampleBrowser.Maui.TreeGrid.Samples.TreeGrid.Models;
    using System.Collections.ObjectModel;

    public class OrderInfoViewModel
    {
        #region Constructor

        public OrderInfoViewModel()
        {
            this.Orders = CreateOrderData();
        }

        #endregion

        #region Properties

        private ObservableCollection<OrderInfo>? orders;

        public ObservableCollection<OrderInfo>? Orders
        {
            get { return orders; }
            set { orders = value; }
        }

        #endregion

        private ObservableCollection<OrderInfo> CreateOrderData()
        {
            // USA Orders
            var usaOrders = new ObservableCollection<OrderInfo>()
        {
            new OrderInfo()
            {
                OrderID = 10001,
                CustomerName = "Andrew Fuller",
                ProductName = "Laptop",
                Country = "USA",
                Quantity = 2,
                TotalPrice = 2400
            },
            new OrderInfo()
            {
                OrderID = 10002,
                CustomerName = "Janet Leverling",
                ProductName = "Monitor",
                Country = "USA",
                Quantity = 5,
                TotalPrice = 1500
            },
            new OrderInfo()
            {
                OrderID = 10003,
                CustomerName = "Steven Buchanan",
                ProductName = "Keyboard",
                Country = "USA",
                Quantity = 10,
                TotalPrice = 500
            }
        };

            // UK Orders
            var ukOrders = new ObservableCollection<OrderInfo>()
        {
            new OrderInfo()
            {
                OrderID = 10004,
                CustomerName = "Nancy Davolio",
                ProductName = "Mouse",
                Country = "UK",
                Quantity = 20,
                TotalPrice = 500
            },
            new OrderInfo()
            {
                OrderID = 10005,
                CustomerName = "Margaret Peacock",
                ProductName = "Printer",
                Country = "UK",
                Quantity = 3,
                TotalPrice = 1350
            }
        };

            // Germany Orders
            var germanyOrders = new ObservableCollection<OrderInfo>()
        {
            new OrderInfo()
            {
                OrderID = 10006,
                CustomerName = "Michael Suyama",
                ProductName = "Tablet",
                Country = "Germany",
                Quantity = 4,
                TotalPrice = 2400
            },
            new OrderInfo()
            {
                OrderID = 10007,
                CustomerName = "Anne Dodsworth",
                ProductName = "Mobile",
                Country = "Germany",
                Quantity = 8,
                TotalPrice = 6400
            }
        };

            // Parent Nodes
            var orderCollection = new ObservableCollection<OrderInfo>()
        {
            new OrderInfo()
            {
                OrderID = 1,
                CustomerName = "North America Orders",
                ProductName = "Region",
                Country = "USA",
                Quantity = 17,
                TotalPrice = 4400,
                Children = usaOrders
            },
            new OrderInfo()
            {
                OrderID = 2,
                CustomerName = "Europe Orders",
                ProductName = "Region",
                Country = "UK",
                Quantity = 23,
                TotalPrice = 1850,
                Children = ukOrders
            },
            new OrderInfo()
            {
                OrderID = 3,
                CustomerName = "Central Europe Orders",
                ProductName = "Region",
                Country = "Germany",
                Quantity = 12,
                TotalPrice = 8800,
                Children = germanyOrders
            }
        };

            // Additional parent nodes to bring the total to 20 records.
            string[] regions = { "South America", "Asia Pacific", "Middle East", "Africa", "Nordic", "Eastern Europe", "Oceania", "Canada", "Mexico", "India", "Japan", "China", "Brazil", "France", "Spain", "Italy", "Netherlands" };
            string[] countries = { "Brazil", "Singapore", "UAE", "Kenya", "Sweden", "Poland", "Australia", "Canada", "Mexico", "India", "Japan", "China", "Brazil", "France", "Spain", "Italy", "Netherlands" };
            string[] products = { "Laptop", "Monitor", "Keyboard", "Mouse", "Printer", "Tablet", "Mobile" };
            string[] customers = { "Andrew Fuller", "Janet Leverling", "Steven Buchanan", "Nancy Davolio", "Margaret Peacock", "Michael Suyama", "Anne Dodsworth" };

            int orderId = 10008;
            for (int i = 0; i < regions.Length; i++)
            {
                var children = new ObservableCollection<OrderInfo>();
                int quantity = 0;
                double total = 0;
                for (int j = 0; j < 2; j++)
                {
                    int q = 2 + ((i + j) % 9);
                    double price = q * (150 + (((i * 2) + j) % 7) * 100);
                    children.Add(new OrderInfo()
                    {
                        OrderID = orderId++,
                        CustomerName = customers[(i + j) % customers.Length],
                        ProductName = products[(i + j) % products.Length],
                        Country = countries[i],
                        Quantity = q,
                        TotalPrice = price
                    });
                    quantity += q;
                    total += price;
                }

                orderCollection.Add(new OrderInfo()
                {
                    OrderID = 4 + i,
                    CustomerName = regions[i] + " Orders",
                    ProductName = "Region",
                    Country = countries[i],
                    Quantity = quantity,
                    TotalPrice = total,
                    Children = children
                });
            }

            return orderCollection;
        }
    }
}
