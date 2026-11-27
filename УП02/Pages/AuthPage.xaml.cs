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
using УП02.Helpers;

namespace УП02.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string Login = LoginTextBox.Text.Trim();
            string Password = Passwordbox.Password;

            if (string.IsNullOrEmpty(Login) || string.IsNullOrEmpty(Password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка",  MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                Users_ user = Core.DB.Users_.FirstOrDefault(u => u.Login == Login && Password == Password);

                if(user == null)
                {
                    MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                CurrentUser.Login(user);
                OpenCatalog();
            }
            catch(Exception ex)
            {
                MessageBox.Show("Не удалось подключиться к базе данны" +
                    "Проверьте, что SQL Server запущен", "Ошибка базы данных", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OpenCatalog()
        {
            MainWindow.Instance.ClearHistory();
            NavigationService.Navigate(new Pages.ProductsPage());
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            CurrentUser.Clear();
            OpenCatalog();
        }
    }
}
