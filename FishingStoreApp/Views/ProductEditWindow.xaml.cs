using System;
using System.IO;
using System.Windows;
using Microsoft.Win32;
using FishingStoreApp.Data;
using FishingStoreApp.Models;

namespace FishingStoreApp.Views
{
    public partial class ProductEditWindow : Window
    {
        private readonly ProductRepository _repo = new();
        private readonly bool _isNew;
        private string? _imagePath;

        public Product Product { get; private set; }

        public ProductEditWindow(Product? product = null)
        {
            InitializeComponent();

            CategoryComboBox.ItemsSource = _repo.GetCategories();
            ManufacturerComboBox.ItemsSource = _repo.GetManufacturers();
            SupplierComboBox.ItemsSource = _repo.GetSuppliers();

            if (product == null)
            {
                _isNew = true;
                Product = new Product
                {
                    Category = CategoryComboBox.Items.Count > 0
                        ? (Category)CategoryComboBox.Items[0]
                        : new Category(),
                    Manufacturer = ManufacturerComboBox.Items.Count > 0
                        ? (Manufacturer)ManufacturerComboBox.Items[0]
                        : new Manufacturer(),
                    Supplier = SupplierComboBox.Items.Count > 0
                        ? (Supplier)SupplierComboBox.Items[0]
                        : new Supplier()
                };
            }
            else
            {
                _isNew = false;
                Product = product;
            }

            LoadProductToForm();
        }

        private void LoadProductToForm()
        {
            ArticleTextBox.Text = Product.Article;
            NameTextBox.Text = Product.Name;
            DescriptionTextBox.Text = Product.Description;
            PriceTextBox.Text = Product.Price.ToString();
            UnitTextBox.Text = Product.Unit;
            QuantityTextBox.Text = Product.QuantityInStock.ToString();
            DiscountTextBox.Text = Product.DiscountPercent.ToString();

            CategoryComboBox.SelectedItem = Product.Category;
            ManufacturerComboBox.SelectedItem = Product.Manufacturer;
            SupplierComboBox.SelectedItem = Product.Supplier;

            _imagePath = Product.ImagePath;
            if (!string.IsNullOrWhiteSpace(_imagePath) && File.Exists(_imagePath))
            {
                ProductImage.Source = new System.Windows.Media.Imaging.BitmapImage(
                    new Uri(_imagePath, UriKind.Absolute));
            }
            else
            {
                ProductImage.Source = null;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ArticleTextBox.Text) ||
                string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Артикул и Название обязательны.", "Ошибка");
                return;
            }

            if (!decimal.TryParse(PriceTextBox.Text.Replace(',', '.'), System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out var price))
            {
                MessageBox.Show("Неверный формат цены.", "Ошибка");
                return;
            }

            if (!int.TryParse(QuantityTextBox.Text, out var qty))
            {
                MessageBox.Show("Неверный формат количества.", "Ошибка");
                return;
            }

            if (!decimal.TryParse(DiscountTextBox.Text.Replace(',', '.'), System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out var discount))
            {
                discount = 0;
            }

            Product.Article = ArticleTextBox.Text.Trim();
            Product.Name = NameTextBox.Text.Trim();
            Product.Description = DescriptionTextBox.Text;
            Product.Price = price;
            Product.Unit = UnitTextBox.Text.Trim();
            Product.QuantityInStock = qty;
            Product.DiscountPercent = discount;

            if (CategoryComboBox.SelectedItem is Category cat)
                Product.Category = cat;
            if (ManufacturerComboBox.SelectedItem is Manufacturer man)
                Product.Manufacturer = man;
            if (SupplierComboBox.SelectedItem is Supplier sup)
                Product.Supplier = sup;

            Product.ImagePath = _imagePath;

            if (_isNew)
            {
                Product.Id = _repo.InsertProduct(Product);
            }
            else
            {
                _repo.UpdateProduct(Product);
            }

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void ChooseImage_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp"
            };

            if (dlg.ShowDialog() == true)
            {
                _imagePath = dlg.FileName;

                ProductImage.Source = new System.Windows.Media.Imaging.BitmapImage(
                    new Uri(_imagePath, UriKind.Absolute));
            }
        }
    }
}
