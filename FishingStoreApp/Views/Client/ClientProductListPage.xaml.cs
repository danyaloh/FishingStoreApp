using System.Windows.Controls;
using FishingStoreApp.ViewModels;

namespace FishingStoreApp.Views
{
    public partial class ClientProductListPage : Page
    {
        public ClientProductListPage()
        {
            InitializeComponent();
            DataContext = new ClientProductListViewModel();
        }
    }
}
