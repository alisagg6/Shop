using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Shop.db;

namespace Shop.Pages
{
    public partial class OrdersPage : Page
    {
        public class OrderDisplay
        {
            public int ID { get; set; }
            public string OrderNumber { get; set; }
            public DateTime OrderDate { get; set; }
            public decimal FinalAmount { get; set; }
            public string StatusName { get; set; }
            public string StatusColor { get; set; }
        }

        public OrdersPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                if (!App.CurrentCustomerID.HasValue)
                {
                    ShowEmptyOrders(true);
                    return;
                }

                using (var context = new DesignerClothingStoreEntities1())
                {
                    var orders = context.Order
                        .Where(o => o.CustomerID == App.CurrentCustomerID.Value)
                        .OrderByDescending(o => o.OrderDate)
                        .ToList();

                    if (orders.Any())
                    {
                        var displayOrders = new List<OrderDisplay>();

                        foreach (var o in orders)
                        {
                            var status = context.OrderStatus.Find(o.StatusID);

                            displayOrders.Add(new OrderDisplay
                            {
                                ID = o.ID,
                                OrderNumber = o.OrderNumber,
                                OrderDate = o.OrderDate,
                                FinalAmount = o.FinalAmount,
                                StatusName = status?.Name ?? "Неизвестно",
                                StatusColor = GetStatusColor(status?.Name)
                            });
                        }

                        OrdersListBox.ItemsSource = displayOrders;
                        TxtOrderCount.Text = $"({orders.Count})";
                        ShowEmptyOrders(false);
                    }
                    else
                    {
                        ShowEmptyOrders(true);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заказов: " + ex.Message);
                ShowEmptyOrders(true);
            }
        }

        private string GetStatusColor(string status)
        {
            switch (status)
            {
                case "Новый": return "#81A69C";
                case "Подтвержден": return "#8B5F65";
                case "Оплачен": return "#C39EA3";
                case "Отправлен": return "#E8B4B8";
                case "Доставлен": return "#81A69C";
                case "Отменен": return "#C97C7C";
                default: return "#757575";
            }
        }

        private void ShowEmptyOrders(bool show)
        {
            EmptyOrdersBorder.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
            OrdersListBox.Visibility = show ? Visibility.Collapsed : Visibility.Visible;
        }

        private void GoToProducts_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new ProductsPage());
        }
    }
}