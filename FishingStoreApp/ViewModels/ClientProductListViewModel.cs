using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using FishingStoreApp.Data;
using FishingStoreApp.Models;

namespace FishingStoreApp.ViewModels
{
    public class ClientProductListViewModel : ViewModelBase
    {
        private readonly ProductRepository _productRepository = new();
        private readonly OrderRepository _orderRepository = new();

        private List<Product> _allProducts = new();

        public ObservableCollection<Product> Products { get; } = new();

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

        private string _selectedDiscountFilter = "Все скидки";
        public string SelectedDiscountFilter
        {
            get => _selectedDiscountFilter;
            set
            {
                _selectedDiscountFilter = value;
                OnPropertyChanged();
                ApplyFilters();
            }
        }

        private string _selectedSortOption = "Без сортировки";
        public string SelectedSortOption
        {
            get => _selectedSortOption;
            set
            {
                _selectedSortOption = value;
                OnPropertyChanged();
                ApplyFilters();
            }
        }

        public ICommand CreateOrderCommand { get; }

        public ClientProductListViewModel()
        {
            CreateOrderCommand = new RelayCommand(p => CreateOrder(p as Product));
            LoadProducts();
        }

        private void LoadProducts()
        {
            _allProducts = _productRepository.GetAllProducts();
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            IEnumerable<Product> query = _allProducts;

            if (!string.IsNullOrWhiteSpace(_searchText))
            {
                var t = _searchText.Trim().ToLower();

                query = query.Where(p =>
                    (!string.IsNullOrEmpty(p.Name) && p.Name.ToLower().Contains(t)) ||
                    (!string.IsNullOrEmpty(p.Article) && p.Article.ToLower().Contains(t)));
            }

            query = SelectedDiscountFilter switch
            {
                "0-9%" => query.Where(p => p.DiscountPercent >= 0 && p.DiscountPercent < 10),
                "10-14%" => query.Where(p => p.DiscountPercent >= 10 && p.DiscountPercent < 15),
                "15% и более" => query.Where(p => p.DiscountPercent >= 15),
                _ => query
            };

            query = SelectedSortOption switch
            {
                "Цена ↑" => query.OrderBy(p => p.Price),
                "Цена ↓" => query.OrderByDescending(p => p.Price),
                _ => query.OrderBy(p => p.Id)
            };

            Products.Clear();
            foreach (var p in query)
                Products.Add(p);
        }

        private void CreateOrder(Product? product)
        {
            if (product == null)
                return;

            if (AppSession.CurrentUser == null)
            {
                MessageBox.Show("Для оформления заказа необходимо войти как клиент.",
                    "Оформление заказа",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            var user = AppSession.CurrentUser;

            if (user.Role != Role.Client)
            {
                MessageBox.Show("Заказы может оформлять только клиент.",
                    "Оформление заказа",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            if (product.QuantityInStock <= 0)
            {
                MessageBox.Show("Товар отсутствует на складе.",
                    "Оформление заказа",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            try
            {
                _orderRepository.CreateSingleProductOrder(product, user.Id, 1);

                MessageBox.Show("Заказ создан.",
                    "Оформление заказа",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                LoadProducts();
            }
            catch
            {
                MessageBox.Show("Ошибка при оформлении заказа.",
                    "Оформление заказа",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
