using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    public partial class RegisterPage : Page
    {
        public RegisterPage()
        {
            InitializeComponent();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                using (var context = new DesignerClothingStoreEntities1())
                {
                    if (context.User.Any(u => u.Login == TxtLogin.Text.Trim()))
                    {
                        ShowError("Логин уже существует");
                        return;
                    }

                    if (context.User.Any(u => u.Email == TxtEmail.Text.Trim()))
                    {
                        ShowError("Email уже используется");
                        return;
                    }

                    if (context.Customer.Any(c => c.Phone == TxtPhone.Text.Trim()))
                    {
                        ShowError("Телефон уже используется");
                        return;
                    }

                    var user = new User
                    {
                        Login = TxtLogin.Text.Trim(),
                        Password = TxtPassword.Password,
                        Email = TxtEmail.Text.Trim(),
                        IsActive = true,
                        RegistrationDate = DateTime.Now,
                        RoleID = 3
                    };

                    context.User.Add(user);
                    context.SaveChanges();

                    var customer = new Customer
                    {
                        FirstName = TxtFirstName.Text.Trim(),
                        LastName = TxtLastName.Text.Trim(),
                        Patronymic = string.IsNullOrEmpty(TxtPatronymic.Text) ? null : TxtPatronymic.Text.Trim(),
                        Phone = TxtPhone.Text.Trim(),
                        Email = TxtEmail.Text.Trim(),
                        BirthDate = DpBirthDate.SelectedDate,
                        RegistrationDate = DateTime.Now,
                        UserID = user.ID
                    };

                    context.Customer.Add(customer);
                    context.SaveChanges();

                    MessageBox.Show("Регистрация успешна!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    NavigationService.Navigate(new LoginPage());
                }
            }
            catch (Exception ex)
            {
                ShowError("Ошибка: " + ex.Message);
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrEmpty(TxtLogin.Text))
            {
                ShowError("Введите логин");
                return false;
            }

            if (string.IsNullOrEmpty(TxtEmail.Text) || !IsValidEmail(TxtEmail.Text))
            {
                ShowError("Введите корректный email");
                return false;
            }

            if (string.IsNullOrEmpty(TxtPassword.Password))
            {
                ShowError("Введите пароль");
                return false;
            }

            if (TxtPassword.Password.Length < 6)
            {
                ShowError("Пароль должен быть не менее 6 символов");
                return false;
            }

            if (TxtPassword.Password != TxtConfirmPassword.Password)
            {
                ShowError("Пароли не совпадают");
                return false;
            }

            if (string.IsNullOrEmpty(TxtFirstName.Text) || string.IsNullOrEmpty(TxtLastName.Text))
            {
                ShowError("Введите имя и фамилию");
                return false;
            }

            if (string.IsNullOrEmpty(TxtPhone.Text))
            {
                ShowError("Введите телефон");
                return false;
            }

            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void ShowError(string message)
        {
            TxtErrorMessage.Text = message;
            ErrorBorder.Visibility = Visibility.Visible;
        }
    }
}