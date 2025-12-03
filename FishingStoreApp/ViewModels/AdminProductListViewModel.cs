using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using FishingStoreApp.Data;
using FishingStoreApp.Models;
using FishingStoreApp.Views;

namespace FishingStoreApp.ViewModels
{
    public class AdminProductListViewModel : ViewModelBase
    {
        private readonly ProductRepository _productRepository = new();

        public ObservableCollection<Product> Products { get; } = new();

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

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        public AdminProductListViewModel()
        {
            AddCommand = new RelayCommand(_ => AddProduct());
            EditCommand = new RelayCommand(_ => EditProduct());
            DeleteCommand = new RelayCommand(_ => DeleteProduct());

            LoadProducts();
        }

        private void LoadProducts()
        {
            Products.Clear();
            var items = _productRepository.GetAllProducts();
            foreach (var p in items)
                Products.Add(p);
        }

        private void AddProduct()
        {
            var product = new Product();

            var window = new ProductEditWindow(product)
            {
                Owner = Application.Current.MainWindow
            };

            if (window.ShowDialog() == true)
            {
                product.Id = _productRepository.InsertProduct(product);
                LoadProducts();
            }
        }

        private void EditProduct()
        {
            if (SelectedProduct == null)
            {
                MessageBox.Show("Сначала выберите товар.", "Редактирование", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var copy = new Product
            {
                Id = SelectedProduct.Id,
                Article = SelectedProduct.Article,
                Name = SelectedProduct.Name,
                Description = SelectedProduct.Description,
                Price = SelectedProduct.Price,
                Unit = SelectedProduct.Unit,
                QuantityInStock = SelectedProduct.QuantityInStock,
                DiscountPercent = SelectedProduct.DiscountPercent,
                ImagePath = SelectedProduct.ImagePath,
                Category = SelectedProduct.Category,
                Manufacturer = SelectedProduct.Manufacturer,
                Supplier = SelectedProduct.Supplier
            };

            var window = new ProductEditWindow(copy)
            {
                Owner = Application.Current.MainWindow
            };

            if (window.ShowDialog() == true)
            {
                _productRepository.UpdateProduct(copy);
                LoadProducts();
            }
        }

        private void DeleteProduct()
        {
            if (SelectedProduct == null)
            {
                MessageBox.Show("Сначала выберите товар.", "Удаление", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Удалить товар \"{SelectedProduct.Name}\"?",
                "Удаление товара",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes)
                return;

            if (!_productRepository.TryDeleteProduct(SelectedProduct.Id, out var error))
            {
                MessageBox.Show(
                    error,
                    "Удаление товара",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            LoadProducts();
        }
    }
}
