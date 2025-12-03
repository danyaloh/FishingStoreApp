using System.Windows;
using FishingStoreApp.Models;

namespace FishingStoreApp.Views
{
    public partial class MainWindow : Window
    {
        private readonly User _currentUser;

        public MainWindow()
            : this(new User
            {
                Id = 0,
                Login = "guest",
                FullName = "Гость",
                Role = Role.Guest
            })
        {
        }

        public MainWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;

            UserNameTextBlock.Text = $"{user.FullName} ({user.Role})";
            ConfigureRole();
        }

        private void ConfigureRole()
        {
            AdminNavPanel.Visibility = Visibility.Collapsed;

            switch (_currentUser.Role)
            {
                case Role.Guest:
                    MainFrame.Navigate(new GuestProductListPage());
                    break;

                case Role.Client:
                    MainFrame.Navigate(new ClientProductListPage());
                    break;

                case Role.Manager:
                    AdminNavPanel.Visibility = Visibility.Visible;
                    MainFrame.Navigate(new ManagerProductListPage());
                    break;

                case Role.Administrator:
                    AdminNavPanel.Visibility = Visibility.Visible;
                    MainFrame.Navigate(new OrdersPage());
                    break;
            }
        }

        private void ProductsButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser.Role == Role.Administrator)
                MainFrame.Navigate(new AdminProductListPage());
            else if (_currentUser.Role == Role.Manager)
                MainFrame.Navigate(new ManagerProductListPage());
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser.Role == Role.Administrator || _currentUser.Role == Role.Manager)
                MainFrame.Navigate(new OrdersPage());
        }
    }
}
