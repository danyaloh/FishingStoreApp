using System.Windows.Controls;
using FishingStoreApp.ViewModels;

namespace FishingStoreApp.Views
{
    public partial class ManagerProductListPage : Page
    {
        public ManagerProductListPage()
        {
            InitializeComponent();
            DataContext = new ManagerProductListViewModel();
        }
    }
}
