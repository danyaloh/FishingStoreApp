using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using FishingStoreApp.Data;
using FishingStoreApp.Models;

namespace FishingStoreApp.ViewModels
{
    public class ManagerProductListViewModel : ViewModelBase
    {
        private readonly ProductRepository _productRepository = new();

        private List<Product> _allProducts = new();

        public ObservableCollection<Product> Products { get; } = new();
        public ObservableCollection<Supplier> Suppliers { get; } = new();

        private Product? _selectedProduct;
        public Product? SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                _selectedProduct = value;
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

        private Supplier? _selectedSupplier;
        public Supplier? SelectedSupplier
        {
            get => _selectedSupplier;
            set
            {
                _selectedSupplier = value;
                OnPropertyChanged();
                ApplyFilters();
            }
        }

        public ICommand RefreshCommand { get; }

        public ManagerProductListViewModel()
        {
            RefreshCommand = new RelayCommand(_ => LoadData());
            LoadData();
        }

        private void LoadData()
        {
            _allProducts = _productRepository.GetAllProducts();

            Suppliers.Clear();
            Suppliers.Add(new Supplier { Id = 0, Name = "Все поставщики" });

            var dbSuppliers = _productRepository.GetSuppliers();
            foreach (var s in dbSuppliers)
                Suppliers.Add(s);

            if (SelectedSupplier == null)
                SelectedSupplier = Suppliers.FirstOrDefault();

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
                    (!string.IsNullOrEmpty(p.Article) && p.Article.ToLower().Contains(t)) ||
                    (p.Category != null && !string.IsNullOrEmpty(p.Category.Name) && p.Category.Name.ToLower().Contains(t)) ||
                    (p.Manufacturer != null && !string.IsNullOrEmpty(p.Manufacturer.Name) && p.Manufacturer.Name.ToLower().Contains(t)) ||
                    (p.Supplier != null && !string.IsNullOrEmpty(p.Supplier.Name) && p.Supplier.Name.ToLower().Contains(t)));
            }

            query = SelectedDiscountFilter switch
            {
                "0-9%" => query.Where(p => p.DiscountPercent >= 0 && p.DiscountPercent < 10),
                "10-14%" => query.Where(p => p.DiscountPercent >= 10 && p.DiscountPercent < 15),
                "15% и более" => query.Where(p => p.DiscountPercent >= 15),
                _ => query
            };

            if (SelectedSupplier != null && SelectedSupplier.Id != 0)
            {
                var supplierId = SelectedSupplier.Id;
                query = query.Where(p => p.Supplier != null && p.Supplier.Id == supplierId);
            }

            query = SelectedSortOption switch
            {
                "Цена ↑" => query.OrderBy(p => p.Price),
                "Цена ↓" => query.OrderByDescending(p => p.Price),
                "Количество ↑" => query.OrderBy(p => p.QuantityInStock),
                "Количество ↓" => query.OrderByDescending(p => p.QuantityInStock),
                _ => query.OrderBy(p => p.Id)
            };

            Products.Clear();
            foreach (var p in query)
                Products.Add(p);
        }
    }
}
