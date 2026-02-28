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
using System.Windows.Shapes;
using Shop.db;

namespace Shop.Windows
{
    public partial class OrderWindow : Window
    {
        private int _orderId;

        public OrderWindow(int orderId)
        {
            InitializeComponent();
            _orderId = orderId;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadOrderDetails();
        }

        private void LoadOrderDetails()
        {
            try
            {
                using (var context = new DesignerClothingStoreEntities1())
                {
                    var order = context.Order.Find(_orderId);
                    if (order == null)
                    {
                        MessageBox.Show("Заказ не найден");
                        this.Close();
                        return;
                    }

                    TxtOrderNumber.Text = $"Заказ {order.OrderNumber}";
                    TxtOrderDate.Text = order.OrderDate.ToString("dd.MM.yyyy HH:mm");

                    var status = context.OrderStatus.Find(order.StatusID);
                    TxtStatus.Text = status?.Name ?? "Неизвестно";

                    var items = new List<object>();
                    var orderItems = context.OrderItem.Where(oi => oi.OrderID == order.ID).ToList();

                    foreach (var oi in orderItems)
                    {
                        var product = context.Product.Find(oi.ProductID);
                        var size = context.Size.Find(oi.SizeID);

                        items.Add(new
                        {
                            ProductName = product?.Name ?? "Товар",
                            SizeName = size?.Name ?? "Без размера",
                            oi.Quantity,
                            oi.Price,
                            TotalPrice = oi.Price * oi.Quantity
                        });
                    }

                    OrderItemsControl.ItemsSource = items;
                    TxtFinalAmount.Text = $"{order.FinalAmount:N0} ₽";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}