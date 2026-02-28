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
using Shop.Pages;

namespace Shop
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateUIAfterLogin();
            NavigateToPage("Products");
        }

        public void UpdateUIAfterLogin()
        {
            if (App.CurrentUserID == 0)
            {
                BtnLogin.Visibility = Visibility.Visible;
                BtnLogout.Visibility = Visibility.Collapsed;
                TxtUserInfo.Text = "Гость";
                BtnAdmin.Visibility = Visibility.Collapsed;
            }
            else
            {
                BtnLogin.Visibility = Visibility.Collapsed;
                BtnLogout.Visibility = Visibility.Visible;
                TxtUserInfo.Text = App.CurrentUserLogin;
                BtnAdmin.Visibility = App.CurrentUserRole == "Администратор" ?
                    Visibility.Visible : Visibility.Collapsed;
            }
        }

        private void NavigateToPage(string pageName)
        {
            switch (pageName)
            {
                case "Products":
                    MainFrame.Navigate(new ProductsPage());
                    break;
                case "Cart":
                    if (App.CurrentUserID == 0)
                    {
                        MessageBox.Show("Для просмотра корзины необходимо авторизоваться",
                            "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                        MainFrame.Navigate(new LoginPage());
                    }
                    else
                    {
                        MainFrame.Navigate(new CartPage());
                    }
                    break;
                case "Orders":
                    if (App.CurrentUserID == 0)
                    {
                        MessageBox.Show("Для просмотра заказов необходимо авторизоваться",
                            "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                        MainFrame.Navigate(new LoginPage());
                    }
                    else
                    {
                        MainFrame.Navigate(new OrdersPage());
                    }
                    break;
                case "Login":
                    MainFrame.Navigate(new LoginPage());
                    break;
            }
        }

        private void BtnProducts_Click(object sender, RoutedEventArgs e) => NavigateToPage("Products");
        private void BtnCart_Click(object sender, RoutedEventArgs e) => NavigateToPage("Cart");
        private void BtnOrders_Click(object sender, RoutedEventArgs e) => NavigateToPage("Orders");
        private void BtnLogin_Click(object sender, RoutedEventArgs e) => NavigateToPage("Login");

        private void BtnAdmin_Click(object sender, RoutedEventArgs e)
        {
            if (App.CurrentUserRole == "Администратор")
            {
                var adminWindow = new Windows.AdminWindow();
                adminWindow.Owner = this;
                adminWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show("У вас нет прав доступа", "Доступ запрещен",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUserID = 0;
            App.CurrentUserLogin = string.Empty;
            App.CurrentUserRoleID = 0;
            App.CurrentUserRole = string.Empty;
            App.CurrentCustomerID = null;

            UpdateUIAfterLogin();
            NavigateToPage("Products");
        }
    }
}