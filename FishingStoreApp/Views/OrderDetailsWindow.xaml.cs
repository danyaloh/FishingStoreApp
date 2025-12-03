using System.Windows;
using System.Windows.Controls;
using FishingStoreApp.Data;
using FishingStoreApp.Models;

namespace FishingStoreApp.Views
{
    public partial class OrderDetailsWindow : Window
    {
        private readonly OrderRepository _orderRepository = new();
        private readonly OrderListItem _order;

        public OrderDetailsWindow(OrderListItem order)
        {
            InitializeComponent();
            _order = order;

            OrderNumberText.Text = $"Заказ №{order.Id}";
            DateText.Text = $"Дата: {order.Date}";
            ClientText.Text = $"Клиент: {order.ClientName}";
            TotalText.Text = $"Сумма: {order.TotalAmount} ₽";

            string status = order.Status;
            foreach (ComboBoxItem item in StatusComboBox.Items)
            {
                if ((string)item.Content == status)
                {
                    StatusComboBox.SelectedItem = item;
                    break;
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (StatusComboBox.SelectedItem is ComboBoxItem item)
            {
                string newStatus = (string)item.Content;
                if (newStatus != _order.Status)
                {
                    _orderRepository.UpdateStatus(_order.Id, newStatus);
                }
            }

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
