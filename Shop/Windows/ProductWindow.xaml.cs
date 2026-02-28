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
    public class ProductSizeItem
    {
        public int SizeID { get; set; }
        public string SizeName { get; set; }
        public bool IsAvailable { get; set; }
        public bool IsSelected { get; set; }
    }

    public partial class ProductWindow : Window
    {
        private int _productId;
        private int quantity = 1;

        public ProductWindow(int productId)
        {
            InitializeComponent();
            _productId = productId;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProductDetails();
        }

        private void LoadProductDetails()
        {
            try
            {
                using (var context = new DesignerClothingStoreEntities1())
                {
                    var product = context.Product.Find(_productId);
                    if (product == null)
                    {
                        MessageBox.Show("Товар не найден");
                        this.Close();
                        return;
                    }

                    this.Title = product.Name;
                    TxtName.Text = product.Name;

                    var brand = context.Brand.Find(product.BrandID);
                    TxtBrand.Text = brand?.Name ?? "Без бренда";

                    TxtPrice.Text = $"{product.Price:N0} ₽";

                    if (product.OldPrice.HasValue)
                    {
                        TxtOldPrice.Text = $"{product.OldPrice:N0} ₽";
                        TxtOldPrice.Visibility = Visibility.Visible;
                    }

                    TxtDescription.Text = product.Description ?? "Нет описания";

                    if (product.QuantityInStock > 0)
                    {
                        StockBorder.Background = new SolidColorBrush(Colors.Green);
                        TxtStock.Text = product.QuantityInStock < 5 ? "Мало" : "В наличии";
                    }
                    else
                    {
                        StockBorder.Background = new SolidColorBrush(Colors.Red);
                        TxtStock.Text = "Нет в наличии";
                    }

                    LoadSizes(context, product.ID);
                    LoadAttributes(context, product.ID);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void LoadSizes(DesignerClothingStoreEntities1 context, int productId)
        {
            try
            {
                var sizes = new List<ProductSizeItem>();
                var productSizes = context.ProductSize.Where(ps => ps.ProductID == productId).ToList();

                foreach (var ps in productSizes)
                {
                    var size = context.Size.Find(ps.SizeID);
                    if (size != null)
                    {
                        sizes.Add(new ProductSizeItem
                        {
                            SizeID = size.ID,
                            SizeName = size.Name,
                            IsAvailable = ps.Quantity > 0,
                            IsSelected = false
                        });
                    }
                }

                SizesItemsControl.ItemsSource = sizes;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки размеров: " + ex.Message);
            }
        }

        private void LoadAttributes(DesignerClothingStoreEntities1 context, int productId)
        {
            try
            {
                var attributes = new List<object>();
                var attributeValues = context.ProductAttributeValue.Where(pav => pav.ProductID == productId).ToList();

                foreach (var av in attributeValues)
                {
                    var attribute = context.ProductAttribute.Find(av.AttributeID);
                    if (attribute != null)
                    {
                        attributes.Add(new
                        {
                            Name = attribute.Name,
                            Value = av.Value
                        });
                    }
                }

                AttributesItemsControl.ItemsSource = attributes;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки характеристик: " + ex.Message);
            }
        }

        private void DecreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            if (quantity > 1)
            {
                quantity--;
                TxtQuantity.Text = quantity.ToString();
            }
        }

        private void IncreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            quantity++;
            TxtQuantity.Text = quantity.ToString();
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (App.CurrentUserID == 0)
            {
                MessageBox.Show("Необходимо авторизоваться");
                return;
            }

            var cartWindow = new CartWindow(_productId);
            cartWindow.Owner = this;
            cartWindow.ShowDialog();
        }

        private void AddToWishlist_Click(object sender, RoutedEventArgs e)
        {
            if (App.CurrentUserID == 0)
            {
                MessageBox.Show("Необходимо авторизоваться");
                return;
            }

            MessageBox.Show("Добавлено в избранное");
        }
    }
}