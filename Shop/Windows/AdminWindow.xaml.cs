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
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();

            try
            {
                if (App.CurrentUserRole != "Администратор")
                {
                    MessageBox.Show("Доступ запрещен");
                    this.Close();
                    return;
                }

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
                this.Close();
            }
        }

        private void LoadData()
        {
            using (var context = new DesignerClothingStoreEntities1())
            {
                var products = context.Product.ToList();
                ProductsList.ItemsSource = products;
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}