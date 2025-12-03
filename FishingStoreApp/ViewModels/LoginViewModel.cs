using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using FishingStoreApp.Models;
using FishingStoreApp.Services;
using FishingStoreApp.Views;

namespace FishingStoreApp.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private readonly AuthService _authService = new();

        private string _login = "";
        public string Login
        {
            get => _login;
            set
            {
                _login = value;
                OnPropertyChanged();
            }
        }

        private string _password = "";
        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
            }
        }

        public ICommand LoginCommand { get; }
        public ICommand GuestCommand { get; }

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(ExecuteLogin);
            GuestCommand = new RelayCommand(ExecuteGuestLogin);
        }

        private void ExecuteLogin(object? parameter)
        {
            try
            {
                var user = _authService.Login(Login, Password);
                if (user == null)
                {
                    MessageBox.Show("Неверный логин или пароль.", "Вход", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var mainWindow = new MainWindow(user);
                mainWindow.Show();

                Application.Current.MainWindow?.Close();
                Application.Current.MainWindow = mainWindow;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при входе: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExecuteGuestLogin(object? parameter)
        {
            var guest = new User
            {
                Id = 0,
                Login = "guest",
                FullName = "Гость",
                Role = Role.Guest
            };

            var mainWindow = new MainWindow(guest);
            mainWindow.Show();

            Application.Current.MainWindow?.Close();
            Application.Current.MainWindow = mainWindow;
        }
    }
}
