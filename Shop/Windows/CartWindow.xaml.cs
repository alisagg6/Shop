using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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
    public class SizeItem
    {
        public int SizeID { get; set; }
        public string SizeName { get; set; }
        public int Quantity { get; set; }
        public bool IsAvailable { get; set; }
        public bool IsSelected { get; set; }
    }

    public partial class CartWindow : Window
    {
        private int productId;
        private int quantity = 1;
        private List<SizeItem> sizes = new List<SizeItem>();

        public CartWindow(int productId)
        {
            InitializeComponent();
            this.productId = productId;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProductData();
            LoadSizes();
        }

        private SqlConnection GetConnection()
        {
            string connectionString = "data source=DESKTOP-4PBR4D7;initial catalog=DesignerClothingStore;integrated security=True;";
            return new SqlConnection(connectionString);
        }

        private void LoadProductData()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT p.Name, p.Price
                        FROM Product p
                        WHERE p.ID = @ProductID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProductID", productId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                TxtProductName.Text = reader.GetString(0);
                                decimal price = reader.GetDecimal(1);
                                TxtPrice.Text = $"{price:N0} ₽";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товара: {ex.Message}");
            }
        }

        private void LoadSizes()
        {
            try
            {
                sizes.Clear();

                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT s.ID, s.Name, ISNULL(ps.Quantity, 0) as Quantity
                        FROM Size s
                        LEFT JOIN ProductSize ps ON s.ID = ps.SizeID AND ps.ProductID = @ProductID
                        ORDER BY s.SortOrder";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProductID", productId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                sizes.Add(new SizeItem
                                {
                                    SizeID = reader.GetInt32(0),
                                    SizeName = reader.GetString(1),
                                    Quantity = reader.GetInt32(2),
                                    IsAvailable = reader.GetInt32(2) > 0,
                                    IsSelected = false
                                });
                            }
                        }
                    }
                }

                SizesItemsControl.ItemsSource = sizes;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки размеров: {ex.Message}");
            }
        }

        private void IncreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            quantity++;
            TxtQuantity.Text = quantity.ToString();
        }

        private void DecreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            if (quantity > 1)
            {
                quantity--;
                TxtQuantity.Text = quantity.ToString();
            }
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (App.CurrentUserID == 0)
            {
                MessageBox.Show("Необходимо авторизоваться");
                return;
            }

            var selectedSize = sizes.FirstOrDefault(s => s.IsSelected);

            if (selectedSize == null)
            {
                MessageBox.Show("Выберите размер");
                return;
            }

            if (selectedSize.Quantity < quantity)
            {
                MessageBox.Show("Недостаточно товара");
                return;
            }

            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();

                    string query = @"
                        IF EXISTS (SELECT 1 FROM Cart WHERE CustomerID = @CustomerID AND ProductID = @ProductID AND SizeID = @SizeID)
                            UPDATE Cart SET Quantity = Quantity + @Quantity 
                            WHERE CustomerID = @CustomerID AND ProductID = @ProductID AND SizeID = @SizeID
                        ELSE
                            INSERT INTO Cart (CustomerID, ProductID, SizeID, Quantity, AddedDate) 
                            VALUES (@CustomerID, @ProductID, @SizeID, @Quantity, GETDATE())";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CustomerID", App.CurrentCustomerID);
                        cmd.Parameters.AddWithValue("@ProductID", productId);
                        cmd.Parameters.AddWithValue("@SizeID", selectedSize.SizeID);
                        cmd.Parameters.AddWithValue("@Quantity", quantity);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Товар добавлен в корзину");
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}