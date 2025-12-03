using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using FishingStoreApp.Data;
using FishingStoreApp.ViewModels;
using FishingStoreApp.Views;    

namespace FishingStoreApp.Views
{
    public partial class OrdersPage : Page
    {
        private readonly OrderRepository _orderRepository = new();

        private OrderListViewModel ViewModel => (OrderListViewModel)DataContext;

        public OrdersPage()
        {
            InitializeComponent();
            DataContext = new OrderListViewModel();
        }

        private void MarkCompletedButton_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModel.SelectedOrder == null)
                return;

            _orderRepository.UpdateStatus(ViewModel.SelectedOrder.Id, "Выполнен");
            ViewModel.Reload();
        }

        private void MarkCanceledButton_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModel.SelectedOrder == null)
                return;

            _orderRepository.UpdateStatus(ViewModel.SelectedOrder.Id, "Отменён");
            ViewModel.Reload();
        }

        private void OrdersGrid_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ViewModel.SelectedOrder == null)
                return;

            var window = new OrderDetailsWindow(ViewModel.SelectedOrder);
            if (window.ShowDialog() == true)
            {
                ViewModel.Reload();
            }
        }
    }
}
