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
    public partial class CartPage : Page
    {
        public class CartItem
        {
            public int ID { get; set; }
            public string ProductName { get; set; }
            public string SizeName { get; set; }
            public int Quantity { get; set; }
            public decimal Price { get; set; }
            public decimal TotalPrice { get; set; }
            public string ImagePath { get; set; }
        }

        public CartPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCart();
        }

        private void LoadCart()
        {
            try
            {
                if (!App.CurrentCustomerID.HasValue)
                {
                    ShowEmptyCart(true);
                    return;
                }

                using (var context = new DesignerClothingStoreEntities1())
                {
                    var cartItems = context.Cart
                        .Where(c => c.CustomerID == App.CurrentCustomerID.Value)
                        .ToList();

                    if (cartItems.Any())
                    {
                        var items = new List<CartItem>();
                        decimal total = 0;

                        foreach (var c in cartItems)
                        {
                            var product = context.Product.Find(c.ProductID);
                            var size = context.Size.Find(c.SizeID);

                            var item = new CartItem
                            {
                                ID = c.ID,
                                ProductName = product?.Name ?? "Товар",
                                SizeName = size?.Name ?? "Без размера",
                                Quantity = c.Quantity,
                                Price = product?.Price ?? 0,
                                TotalPrice = (product?.Price ?? 0) * c.Quantity,
                                ImagePath = "/Images/no-image.png"
                            };

                            items.Add(item);
                            total += item.TotalPrice;
                        }

                        CartListBox.ItemsSource = items;
                        TxtTotalAmount.Text = $"Итого: {total:N0} ₽";
                        ShowEmptyCart(false);
                    }
                    else
                    {
                        ShowEmptyCart(true);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки корзины: " + ex.Message);
                ShowEmptyCart(true);
            }
        }

        private void ShowEmptyCart(bool show)
        {
            EmptyCartBorder.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
            CartListBox.Visibility = show ? Visibility.Collapsed : Visibility.Visible;
        }

        private void GoToProducts_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new ProductsPage());
        }

        private void Checkout_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция оформления заказа будет добавлена позже",
                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}