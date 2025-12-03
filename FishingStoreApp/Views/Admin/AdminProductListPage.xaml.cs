using System.Windows.Controls;
using FishingStoreApp.ViewModels;

namespace FishingStoreApp.Views
{
    public partial class AdminProductListPage : Page
    {
        public AdminProductListPage()
        {
            InitializeComponent();
            DataContext = new AdminProductListViewModel();
        }
    }
}
