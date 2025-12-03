using System.Collections.ObjectModel;
using FishingStoreApp.Data;
using FishingStoreApp.Models;

namespace FishingStoreApp.ViewModels
{
    public class ProductListViewModel : ViewModelBase
    {
        private readonly ProductRepository _repo = new();

        public ObservableCollection<Product> Products { get; } = new();

        public ProductListViewModel()
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            Products.Clear();
            var items = _repo.GetAllProducts();
            foreach (var p in items)
            {
                Products.Add(p);
            }
        }
    }
}
