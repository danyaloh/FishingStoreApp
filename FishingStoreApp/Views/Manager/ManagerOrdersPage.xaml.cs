using System.Windows.Controls;
using FishingStoreApp.ViewModels;

namespace FishingStoreApp.Views.Manager
{
    public partial class ManagerOrdersPage : Page
    {
        public ManagerOrdersPage()
        {
            InitializeComponent();
            DataContext = new OrderListViewModel();
        }
    }
}
