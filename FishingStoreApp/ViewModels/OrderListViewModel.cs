using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using FishingStoreApp.Data;
using FishingStoreApp.Models;

namespace FishingStoreApp.ViewModels
{
    public class OrderListViewModel : ViewModelBase
    {
        private readonly OrderRepository _orderRepository = new();

        private List<OrderListItem> _allOrders = new();

        public ObservableCollection<OrderListItem> Orders { get; } = new();

        private OrderListItem? _selectedOrder;
        public OrderListItem? SelectedOrder
        {
            get => _selectedOrder;
            set
            {
                _selectedOrder = value;
                OnPropertyChanged();
            }
        }

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                ApplyFilters();
            }
        }

        private string _selectedStatus = "Все";
        public string SelectedStatus
        {
            get => _selectedStatus;
            set
            {
                _selectedStatus = value;
                OnPropertyChanged();
                ApplyFilters();
            }
        }

        public IReadOnlyList<string> Statuses { get; } =
            new[] { "Все", "Новый", "Выполнен", "Отменён" };

        public ICommand RefreshCommand { get; }

        public OrderListViewModel()
        {
            RefreshCommand = new RelayCommand(_ => LoadOrders());
            LoadOrders();
        }

        public void Reload()
        {
            LoadOrders();
        }

        private void LoadOrders()
        {
            _allOrders = _orderRepository.GetOrders();
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            IEnumerable<OrderListItem> query = _allOrders;

            if (!string.IsNullOrWhiteSpace(_searchText))
            {
                var t = _searchText.Trim().ToLower();

                query = query.Where(o =>
                    o.Id.ToString().Contains(t) ||
                    (!string.IsNullOrEmpty(o.ClientName) && o.ClientName.ToLower().Contains(t)));
            }

            if (_selectedStatus != "Все")
            {
                query = query.Where(o => o.Status == _selectedStatus);
            }

            Orders.Clear();
            foreach (var o in query)
                Orders.Add(o);
        }
    }
}
