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
using Toys.Helpers;
using УП02.Helpers;

namespace Toys
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static MainWindow Instance { get; private set; }
        public MainWindow()
        {
            InitializeComponent();
            Instance = this;

            MainFrame.Navigated += MainFrame_Navigated;

            MainFrame.Navigate(new Pages.AuthPage());
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            if (MainFrame.Content is Pages.ProductsPage || MainFrame.Content is Pages.AuthPage)
            {
                ClearHistory();
            }

            bool isAuthPage = MainFrame.Content is Pages.AuthPage;

            BackButton.Visibility = MainFrame.CanGoBack ? Visibility.Visible : Visibility.Collapsed;
            LogoutButton.Visibility = isAuthPage ? Visibility.Collapsed : Visibility.Visible;
            UserNameText.Text = isAuthPage ? string.Empty : CurrentUser.FullName;

            if (MainFrame.Content is Page page)
            {
                Title = page.Title;
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
            {
                MainFrame.GoBack();
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            CurrentUser.Clear();
            ClearHistory();
            MainFrame.Navigate(new Pages.AuthPage());
        }

        public void ClearHistory()
        {
            while (MainFrame.CanGoBack)
            {
                MainFrame.RemoveBackEntry();
            }
        }
    }
}
