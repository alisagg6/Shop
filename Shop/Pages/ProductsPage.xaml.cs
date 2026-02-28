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
using Shop.Windows;

namespace Shop.Pages
{
    public partial class ProductsPage : Page
    {
        private List<Product> allProducts = new List<Product>();
        private List<Category> categories = new List<Category>();
        private List<Brand> brands = new List<Brand>();

        public class DisplayProduct
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public string BrandName { get; set; }
            public decimal Price { get; set; }
        }

        public ProductsPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (var context = new DesignerClothingStoreEntities1())
                {
                    categories = context.Category.ToList();
                    brands = context.Brand.ToList();
                    allProducts = context.Product.Where(p => p.IsActive).ToList();

                    foreach (var cat in categories)
                    {
                        CmbCategory.Items.Add(new ComboBoxItem { Content = cat.Name });
                    }

                    foreach (var brand in brands)
                    {
                        CmbBrand.Items.Add(new ComboBoxItem { Content = brand.Name });
                    }

                    ShowProducts(allProducts);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void ShowProducts(List<Product> products)
        {
            var displayList = new List<DisplayProduct>();

            foreach (var p in products)
            {
                string brandName = "Без бренда";
                var brand = brands.FirstOrDefault(b => b.ID == p.BrandID);
                if (brand != null) brandName = brand.Name;

                displayList.Add(new DisplayProduct
                {
                    ID = p.ID,
                    Name = p.Name,
                    BrandName = brandName,
                    Price = p.Price
                });
            }

            ProductsListBox.ItemsSource = displayList;
        }

        private void FilterProducts()
        {
            var filtered = allProducts.ToList();

            if (CmbCategory.SelectedIndex > 0)
            {
                string selectedCat = (CmbCategory.SelectedItem as ComboBoxItem)?.Content.ToString();
                var category = categories.FirstOrDefault(c => c.Name == selectedCat);
                if (category != null)
                    filtered = filtered.Where(p => p.CategoryID == category.ID).ToList();
            }

            if (CmbBrand.SelectedIndex > 0)
            {
                string selectedBrand = (CmbBrand.SelectedItem as ComboBoxItem)?.Content.ToString();
                var brand = brands.FirstOrDefault(b => b.Name == selectedBrand);
                if (brand != null)
                    filtered = filtered.Where(p => p.BrandID == brand.ID).ToList();
            }

            ShowProducts(filtered);
        }

        private void CmbCategory_SelectionChanged(object sender, SelectionChangedEventArgs e) => FilterProducts();
        private void CmbBrand_SelectionChanged(object sender, SelectionChangedEventArgs e) => FilterProducts();
    }
}