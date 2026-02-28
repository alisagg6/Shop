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
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = TxtLogin.Text.Trim();
            string password = TxtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ShowError("Введите логин и пароль");
                return;
            }

            try
            {
                using (var context = new DesignerClothingStoreEntities1())
                {
                    var user = context.User.FirstOrDefault(u => u.Login == login && u.Password == password);

                    if (user != null)
                    {
                        if (!user.IsActive)
                        {
                            ShowError("Аккаунт заблокирован");
                            return;
                        }

                        var role = context.Role.Find(user.RoleID);
                        var customer = context.Customer.FirstOrDefault(c => c.UserID == user.ID);

                        App.CurrentUserID = user.ID;
                        App.CurrentUserLogin = user.Login;
                        App.CurrentUserRoleID = user.RoleID;
                        App.CurrentUserRole = role?.Name ?? "Пользователь";
                        App.CurrentCustomerID = customer?.ID;

                        user.LastLoginDate = DateTime.Now;
                        context.SaveChanges();

                        if (Application.Current.MainWindow is MainWindow mainWindow)
                        {
                            mainWindow.UpdateUIAfterLogin();
                        }

                        NavigationService?.Navigate(new ProductsPage());
                    }
                    else
                    {
                        ShowError("Неверный логин или пароль");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Ошибка: " + ex.Message);
            }
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new RegisterPage());
        }

        private void ShowError(string message)
        {
            TxtErrorMessage.Text = message;
            ErrorBorder.Visibility = Visibility.Visible;
        }
    }
}