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

namespace Toys.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductsPage.xaml
    /// </summary>
    public partial class ProductsPage : Page
    {
        private List<ProductItem> _allProducts;
        public ProductsPage()
        {
            InitializeComponent();
            ConfigureInterfaceForRole();
            LoadProducts();
        }

        private void ConfigureInterfaceForRole()
        {
            if (CurrentUser.CanSearchAndort) { ControlPanel.Visibility = Visibility.Visible; }
            if (CurrentUser.IsAdmin) { AddProductButton.Visibility = Visibility.Visible; }
        }

        private void LoadProducts()
        {
            try
            {
                _allProducts = Core.DB.Products.ToList().Select(ProductItem.FromEntity).ToList();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                string details = ex.InnerException != null
        ? ex.Message + "\n\n" + ex.InnerException.Message
        : ex.Message;

                MessageBox.Show("Не удалось загрузить список товаров.\n\n" + details,
                    "Ошибка загрузки", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ApplyFilters()
        {
            if (_allProducts == null)
            {
                return;
            }

            IEnumerable<ProductItem> result = _allProducts.Where(MatchesSearch)
                .Where(MatchesDiscountRange);

            result = SortProducts(result);
            ProductsListBox.ItemsSource = result.ToList();
        }

        private bool MatchesSearch(ProductItem product)
        {
            string text = SearchTextBox.Text.Trim();
            if (text.Length == 0) { return true; }

            // Каждое слово запроса должно найтись хотя бы в одном текстовом поле
            string[] words = text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            string[] fields =
            {
                product.Article,
                product.ProductName,
                product.CategoryName,
                product.Description,
                product.ManufacturerName,
                product.SupplierName,
                product.Unit
            };
            return words.All(word => fields.Any(field => field != null &&
                field.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0));
        }

        private bool MatchesDiscountRange(ProductItem product)
        {
            switch (FilterCompboBox.SelectedIndex)
            {
                case 1:
                    return product.Discount < 12;
                case 2:
                    return product.Discount >= 12 && product.Discount < 19;
                case 3:
                    return product.Discount >= 19;
                default:
                    return true;
            }
        }

        private IEnumerable<ProductItem> SortProducts(IEnumerable<ProductItem> product)
        {
            switch (SortComboBox.SelectedIndex)
            {
                case 1:
                    return product.OrderBy(p => p.StockQuantity);
                case 2:
                    return product.OrderByDescending(p => p.StockQuantity);
                case 3:
                    return product.OrderBy(p => p.Price);
                case 4:
                    return product.OrderByDescending(p => p.Price);
                case 5:
                    return product.OrderBy(p => p.Discount);
                case 6:
                    return product.OrderByDescending(p => p.Discount);
                default:
                    return product;
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void Control_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ProductsListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            // Редактировать может только администратор
            if (!CurrentUser.IsAdmin)
            {
                return;
            }

            // Ищем строку списка, по которой щёлкнули. Если щёлкнули по пустому месту
            // или по полосе прокрутки, строки нет, и ничего открывать не нужно
            var row = ItemsControl.ContainerFromElement(ProductsListBox, e.OriginalSource as DependencyObject)
                as ListBoxItem;

            if (row == null)
            {
                return;
            }

            var selected = (ProductItem)row.DataContext;
            OpenProductEditor(selected);
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            OpenProductEditor(null);
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrdersPage());
        }

        private void OpenProductEditor(ProductItem product)
        {
            var window = new Dialogs.ProductEditWindow(product?.Entity);
            window.Owner = Window.GetWindow(this);

            if (window.ShowDialog() == true)
            {
                LoadProducts();
            }
        }
    }
}
