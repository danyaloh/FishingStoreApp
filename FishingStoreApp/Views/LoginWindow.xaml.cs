using System.Windows;
using System.Windows.Controls;
using FishingStoreApp.ViewModels;

namespace FishingStoreApp.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm &&
                sender is PasswordBox pb)
            {
                vm.Password = pb.Password;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
