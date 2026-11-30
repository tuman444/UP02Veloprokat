using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using УП02.Helpers;

namespace УП02.Dialogs
{
    /// <summary>
    /// Логика взаимодействия для OrderEditWindow.xaml
    /// </summary>
    public partial class OrderEditWindow : Window
    {
        private const int ClientRoleId = 3;
        private readonly Orders_ _order;
        private readonly bool _isNew;
        public OrderEditWindow(Orders_ order)
        {
            InitializeComponent();

            _isNew = order == null;
            _order = order ?? new Orders_();

            StatusComboBox.ItemsSource = Core.DB.OrderStatuses_.ToList();
            PickupComboBox.ItemsSource = Core.DB.PickupPoints_.ToList();
            ClientComboBox.ItemsSource = Core.DB.Users_.Where(u => u.RoleID == ClientRoleId).ToList();

            if (_isNew)
            {
                PrepareForAdding();
            }
            else
            {
                FillFromOrder();
            }
        }
        private void PrepareForAdding()
        {
            Title = "Добавление заказа";
            DeleteButton.Visibility = Visibility.Collapsed;
            StatusComboBox.SelectedIndex = 0;
            OrderDatePicker.SelectedDate = DateTime.Today;
        }

        private void FillFromOrder()
        {
            Title = "Редактирование заказа № " + _order.OrderID;

            var articles = Core.DB.Products_.ToDictionary(p => p.ID, p => p.Article);
            var items = Core.DB.OrderItems_.Where(i => i.OrderId == _order.OrderID).ToList();
            ArticleTextBox.Text = OrderCard.FormatComposition(items, articles);

            StatusComboBox.SelectedValue = _order.StatusId;
            PickupComboBox.SelectedValue = _order.PickupPointId;
            ClientComboBox.SelectedValue = _order.UserId;
            OrderDatePicker.SelectedDate = _order.OrderDate;
            DeliveryDatePicker.SelectedDate = _order.DeliveryDate;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var error = new List<string>();

            Dictionary<int, int> composition = ParseComposition(ArticleTextBox.Text, error);
            ValidateFields(error);

            if(error.Count > 0)
            {
                MessageBox.Show("Исправьте ошибки и попробуйте снова:\n\n• " + string.Join("\n• ", error),
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (DbContextTransaction transaction = Core.DB.Database.BeginTransaction())
                {
                    ApplyFieldsToOrder();
                    if (_isNew)
                    {
                        _order.OrderID = (Core.DB.Orders_.Max(o => (int?)o.OrderID) ?? 0) + 1;
                        _order.ReceiveCode = (Core.DB.Orders_.Max(o => (int?)o.ReceiveCode) ?? 900) + 1;
                        Core.DB.Orders_.Add(_order);
                    }
                    else
                    {
                        Core.DB.OrderItems_.RemoveRange(
                            Core.DB.OrderItems_.Where(i => i.OrderId == _order.OrderID).ToList());
                    }
                    Core.DB.SaveChanges();

                    foreach (KeyValuePair<int, int> line in composition)
                    {
                        Core.DB.OrderItems_.Add(new OrderItems_
                        {
                            OrderId = _order.OrderID,
                            ProductID = line.Key,
                            Quantity = line.Value
                        });
                    }

                    Core.DB.SaveChanges();
                    transaction.Commit();
                }

                DialogResult = true;
            }
            catch (Exception ex)
            {
                DiscardChanges();

                MessageBox.Show("Не удалось сохранить заказ. Проверьте введённые данные и подключение к базе данных.\n\n"
                    + GetErrorDetails(ex),
                    "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFieldsToOrder()
        {
            _order.StatusId = (int)StatusComboBox.SelectedValue;
            _order.PickupPointId = (int)PickupComboBox.SelectedValue;
            _order.UserId = (int)ClientComboBox.SelectedValue;
            _order.OrderDate = OrderDatePicker.SelectedDate.Value;
            _order.DeliveryDate = DeliveryDatePicker.SelectedDate.Value;
        }

        private void ValidateFields(List<string> errors)
        {
            if (StatusComboBox.SelectedValue == null)
            {
                errors.Add("Выберите статус заказа из списка.");
            }

            if (PickupComboBox.SelectedValue == null)
            {
                errors.Add("Выберите адрес пункта выдачи из списка.");
            }

            if (ClientComboBox.SelectedValue == null)
            {
                errors.Add("Выберите клиента из списка.");
            }

            DateTime? orderDate = OrderDatePicker.SelectedDate;
            DateTime? deliveryDate = DeliveryDatePicker.SelectedDate;

            if (orderDate == null)
            {
                errors.Add("Укажите дату заказа.");
            }

            if (deliveryDate == null)
            {
                errors.Add("Укажите дату выдачи.");
            }

            if (orderDate != null && deliveryDate != null && deliveryDate < orderDate)
            {
                errors.Add("Дата выдачи не может быть раньше даты заказа.");
            }
        }

        // Разбирает «А112Т4, 2, G843H5, 2» в словарь «ID товара -> количество»
        private static Dictionary<int, int> ParseComposition(string text, List<string> errors)
        {
            var result = new Dictionary<int, int>();

            string[] parts = text
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(part => part.Trim())
                .ToArray();

            if (parts.Length == 0 || parts.Length % 2 != 0)
            {
                errors.Add("Состав заказа укажите парами «артикул, количество», " +
                    "например: А112Т4, 2, G843H5, 2.");
                return result;
            }

            List<Products_> products = Core.DB.Products_.ToList();

            for (int i = 0; i < parts.Length; i += 2)
            {
                string article = parts[i];

                Products_ product = products.FirstOrDefault(p =>
                    NormalizeArticle(p.Article) == NormalizeArticle(article));

                if (product == null)
                {
                    errors.Add("Товар с артикулом «" + article + "» не найден.");
                    continue;
                }

                if (!int.TryParse(parts[i + 1], out int quantity) || quantity <= 0)
                {
                    errors.Add("Для артикула «" + article + "» количество должно быть целым числом больше 0.");
                    continue;
                }

                if (result.ContainsKey(product.ID))
                {
                    errors.Add("Артикул «" + article + "» указан дважды. Объедините количества в одну запись.");
                    continue;
                }

                result[product.ID] = quantity;
            }

            return result;
        }

        // Русские и латинские буквы в артикулах выглядят одинаково (А и A, Т и T),
        // поэтому для сравнения приводим похожие русские буквы к латинским
        private static string NormalizeArticle(string article)
        {
            const string cyrillic = "АВЕКМНОРСТХ";
            const string latin = "ABEKMHOPCTX";

            char[] chars = article.Trim().ToUpperInvariant().ToCharArray();

            for (int i = 0; i < chars.Length; i++)
            {
                int index = cyrillic.IndexOf(chars[i]);

                if (index >= 0)
                {
                    chars[i] = latin[index];
                }
            }

            return new string(chars);
        }

        // Удаление

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult answer = MessageBox.Show(
                "Удалить заказ № " + _order.OrderID + " вместе с его составом? Это действие нельзя отменить.",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (answer != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                using (DbContextTransaction transaction = Core.DB.Database.BeginTransaction())
                {
                    Core.DB.OrderItems_.RemoveRange(
                        Core.DB.OrderItems_.Where(i => i.OrderId == _order.OrderID).ToList());
                    Core.DB.Orders_.Remove(_order);

                    Core.DB.SaveChanges();
                    transaction.Commit();
                }

                DialogResult = true;
            }
            catch (Exception ex)
            {
                DiscardChanges();

                MessageBox.Show("Не удалось удалить заказ.\n\n" + GetErrorDetails(ex),
                    "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Вспомогательные методы

        // После ошибки возвращаем общий контекст в состояние «как в БД»
        private void DiscardChanges()
        {
            foreach (var entry in Core.DB.ChangeTracker.Entries().ToList())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.State = EntityState.Detached;
                }
                else if (entry.State != EntityState.Unchanged)
                {
                    entry.Reload();
                }
            }

            // Заказ мог уже успеть сохраниться внутри отменённой транзакции
            if (_isNew)
            {
                Core.DB.Entry(_order).State = EntityState.Detached;
            }
            else
            {
                Core.DB.Entry(_order).Reload();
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
