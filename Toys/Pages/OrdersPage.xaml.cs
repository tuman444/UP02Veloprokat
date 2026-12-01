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
using Toys.Dialogs;
using Toys.Helpers;
using УП02.Helpers;

namespace Toys.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrdersPage.xaml
    /// </summary>
    public partial class OrdersPage : Page
    {
        public OrdersPage()
        {
            InitializeComponent();
            if (CurrentUser.IsAdmin)
            {
                AddOrderButton.Visibility = Visibility.Visible;
            }
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                var statuses = Core.DB.OrderStatuses.ToDictionary(s => s.Id, s => s.StatusName);
                var addresses = Core.DB.PickupPoints.ToDictionary(p => p.Id, p => p.Address);
                var articles = Core.DB.Products.ToDictionary(p => p.Id, p => p.AIrticle);
                var itemsByOrder = Core.DB.OrderItems.ToList().ToLookup(i => i.OrderId);

                OrdersListBox.ItemsSource = Core.DB.Orders.ToList().OrderBy(o => o.Id)
                    .Select(o => new OrderCard
                    {
                        Entity = o,
                        Composition = OrderCard.FormatComposition(itemsByOrder[o.Id], articles),
                        StatusName = OrderCard.Lookup(statuses, o.StatusId),
                        PickupAddress = OrderCard.Lookup(addresses, o.PickupPointId),
                        OrderDate = o.OrderDate,
                        DeliveryDate = o.DeliveryDate
                    }).ToList();
            }
            catch (Exception)
            {
                MessageBox.Show("Не удалось загрузить список заказов. Проверьте подключение к базе данных.",
                   "Ошибка загрузки", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OrdersListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            // Редактировать может только администратор
            if (!CurrentUser.IsAdmin)
            {
                return;
            }

            // Ищем строку списка, по которой щёлкнули. Если щёлкнули по пустому месту
            // или по полосе прокрутки, строки нет, и ничего открывать не нужно
            var row = ItemsControl.ContainerFromElement(OrdersListBox, e.OriginalSource as DependencyObject)
                as ListBoxItem;

            if (row == null)
            {
                return;
            }

            var selected = (OrderCard)row.DataContext;
            OpenOrderEditor(selected.Entity);

        }

        private void AddOrderButton_Click(object sender, RoutedEventArgs e)
        {
            OpenOrderEditor(null);
        }

        private void OpenOrderEditor(Orders order)
        {
            var window = new OrderEditWindow(order);
            window.Owner = Window.GetWindow(this);

            if (window.ShowDialog() == true)
            {
                LoadOrders();
            }
        }
    }
}
