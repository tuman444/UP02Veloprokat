using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Navigation;
using УП02.Helpers;

namespace УП02.Dialogs
{
    /// <summary>
    /// Логика взаимодействия для ProductEditPage.xaml
    /// </summary>
    public partial class ProductEditPage : Window
    {
        private static readonly CultureInfo RussianCulture = new CultureInfo("ru-RU");

        private readonly Products_ _product;
        private readonly bool _isNew;

        private string _selectedPhotoPath;
        public ProductEditPage(Products_ product)
        {
            InitializeComponent();

            _isNew = product == null;
            _product = product ?? new Products_();

            CategoryComboBox.ItemsSource = Core.DB.Categories_.ToList();
            ManufacturerComboBox.ItemsSource = Core.DB.Manufacturers_.ToList();
            SupplierComboBox.ItemsSource = Core.DB.Suppliers_.ToList();

            if (_isNew)
            {
                PrepareForAdding();
            }
            else
            {
                FillFromProduct();
            }
        }

        private void PrepareForAdding()
        {
            Title = "Добавление товара";
            IdPanel.Visibility = Visibility.Collapsed;
            DeleteButton.Visibility = Visibility.Collapsed;
            QuantityTextBox.Text = "0";
            DiscountTextBox.Text = "0";
            PhotoImage.Source = ImageHelper.Load(null);
        }

        private void FillFromProduct()
        {
            Title = "Редактирование товара";
            IdTextBox.Text = _product.ID.ToString();
            ArticleTextBox.Text = _product.Article;
            ProductNameTextBox.Text = _product.Product_Name;
            CategoryComboBox.SelectedValue = _product.CategoryID;
            DescriptionTextBox.Text = _product.Description;
            ManufacturerComboBox.SelectedValue = _product.ManufacturerID;
            SupplierComboBox.SelectedValue = _product.SupplierID;
            PriceTextBox.Text = _product.Price.ToString("0.00", RussianCulture);
            UnitTextBox.Text = _product.Unit;
            QuantityTextBox.Text = _product.StockQuantity.ToString();
            DiscountTextBox.Text = _product.Discount.ToString();
            PhotoImage.Source = ImageHelper.Load(_product.PhotoPath);
        }

        private void ChoosePhotoButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Выбрать фото товара",
                Filter = "Изображения: (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
            };

            if ( dialog.ShowDialog(Window.GetWindow(this)) != true)
            {
                return;
            }

            try
            {
                PhotoImage.Source = ImageHelper.LoadFromFile(dialog.FileName);
                _selectedPhotoPath = dialog.FileName;
            }
            catch (Exception)
            {
                MessageBox.Show("Не удалось открыть файл. Выберите изображение в формате JPG или PNG.",
                    "Ошибка загрузки фото", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void IntegerTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(char.IsDigit);
        }

        private void PriceTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(c => char.IsDigit(c) || c == ',' || c == '.');
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            List<string> errors = ValidateInput(out decimal price, out int quantity, out int discount);
            if (errors.Count > 0)
            {
                MessageBox.Show("Исправьте ошибки и попробуйте снова:\n\n• " + string.Join("\n• ", errors),
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string oldPhoto = _product.PhotoPath;
            string createdPhoto = null;

            try
            {
                if(_selectedPhotoPath != null)
                {
                    createdPhoto = ImageHelper.SaveResized(_selectedPhotoPath);
                    _product.PhotoPath = createdPhoto;
                }
                _product.Article = ArticleTextBox.Text.Trim();
                _product.Product_Name = ProductNameTextBox.Text.Trim();
                _product.CategoryID = (int)CategoryComboBox.SelectedValue;
                _product.Description = DescriptionTextBox.Text.Trim();
                _product.ManufacturerID = (int)ManufacturerComboBox.SelectedValue;
                _product.SupplierID = (int)SupplierComboBox.SelectedValue;
                _product.Price = price;
                _product.Unit = UnitTextBox.Text.Trim();
                _product.StockQuantity = quantity;
                _product.Discount = discount;

                if (_isNew)
                {
                    _product.ID = GetNextId();
                    Core.DB.Products_.Add(_product);
                }
                Core.DB.SaveChanges();

                if (createdPhoto != null)
                {
                    DeletePhotoIfUnused(oldPhoto);
                }
                DialogResult = true;
            }
            catch (Exception ex)
            {
                RollBackChanges();

                if(createdPhoto != null)
                {
                    ImageHelper.Delete(createdPhoto);
                }

                MessageBox.Show("Не удалось сохранить товар. Проверьте введённые данные и подключение к базе данных.\n\n"
                    + GetErrorDetails(ex),
                    "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private List<string> ValidateInput(out decimal price, out int quantity, out int discount)
        {
            var errors = new List<string>();
            string Article = ArticleTextBox.Text.Trim();

            if(Article.Length == 0)
            {
                errors.Add("Укажите артикул.");
            }
            else if(Core.DB.Products_.Any(p => p.Article == Article && p.ID != _product.ID))
            {
                errors.Add("Товар с таким артикулом уже есть. Введите другой артикул.");
            }
            if(ProductNameTextBox.Text.Trim().Length == 0)
            {
                errors.Add("Укажите наименование товара");
            }
            if(CategoryComboBox.SelectedValue == null)
            {
                errors.Add("Укажите категорию товара");
            }
            if(ManufacturerComboBox.SelectedValue == null)
            {
                errors.Add("Укажите производителя товара");
            }
            if(SupplierComboBox.SelectedValue == null)
            {
                errors.Add("Укажите поставщика товара");
            }
            if (UnitTextBox.Text.Trim().Length == 0)
            {
                errors.Add("Укажите единицу измерения, например «шт.».");
            }
            if (!TryParsePrice(PriceTextBox.Text, out price))
            {
                errors.Add("Цена должна быть числом, например 1250,50.");
            }
            else if (price < 0)
            {
                errors.Add("Цена не может быть отрицательной.");
            }
            else if (Math.Round(price, 2) != price)
            {
                errors.Add("В цене допускается не более двух знаков после запятой.");
            }

            if (!int.TryParse(QuantityTextBox.Text.Trim(), out quantity) || quantity < 0)
            {
                errors.Add("Количество на складе должно быть целым числом не меньше 0.");
            }

            if (!int.TryParse(DiscountTextBox.Text.Trim(), out discount) || discount < 0 || discount > 100)
            {
                errors.Add("Скидка должна быть целым числом от 0 до 100.");
            }

            return errors;
        }

        private static bool TryParsePrice(string text, out decimal price)
        {
            string normalized = text.Trim().Replace(".", ",");
            return decimal.TryParse(normalized, NumberStyles.Number, RussianCulture, out price);
        }

        private static int GetNextId()
        {
            return (Core.DB.Products_.Max(p => (int?)p.ID) ?? 0) + 1;
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            bool isInOrder = Core.DB.OrderItems_.Any(item => item.ProductID == _product.ID);

            if (isInOrder)
            {
                MessageBox.Show("Этот товар нельзя удалить, потому что он есть в заказах. " +
                    "Сначала удалите заказы с этим товаром или измените в них состав.",
                    "Удаление невозможно", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult answer = MessageBox.Show("Удвлить товар " + _product.Product_Name + "?\nЭто действие нельзя отменить.",
                "Подтверждени удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (answer != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                string photo = _product.PhotoPath;

                Core.DB.Products_.Remove(_product);
                Core.DB.SaveChanges();

                DeletePhotoIfUnused(photo);
                DialogResult = true;
            }
            catch(Exception ex)
            {
                RollBackChanges();
                MessageBox.Show("Не удалось удалить товар.\n\n" + GetErrorDetails(ex),
                    "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RollBackChanges()
        {
            var entry = Core.DB.Entry(_product);
            if (_isNew)
            {
                entry.State = EntityState.Detached;
            }
            else
            {
                entry.Reload();
            }
        }

        private void DeletePhotoIfUnused(string filename)
        {
            if (string.IsNullOrEmpty(filename))
            {
                return;
            }

            bool usedByOthers = Core.DB.Products_.Any(p => p.PhotoPath == filename);

            if (!usedByOthers)
            {
                ImageHelper.Delete(filename);
            }
        }

        private static string GetErrorDetails(Exception ex)
        {
            while (ex.InnerException != null)
            {
                ex = ex.InnerException;
            }

            return ex.Message;
        }
    }
}
