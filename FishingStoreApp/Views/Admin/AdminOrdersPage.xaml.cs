using System.Windows.Controls;
using FishingStoreApp.ViewModels;

namespace FishingStoreApp.Views.Admin
{
    public partial class AdminOrdersPage : Page
    {
        public AdminOrdersPage()
        {
            InitializeComponent();
            DataContext = new OrderListViewModel();
        }
    }
}
