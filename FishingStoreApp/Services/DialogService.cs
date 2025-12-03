using System.Windows;

namespace FishingStoreApp.Services
{
    public static class DialogService
    {
        public static void ShowInfo(string message, string title = "Информация")
            => MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);

        public static void ShowError(string message, string title = "Ошибка")
            => MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);

        public static void ShowWarning(string message, string title = "Предупреждение")
            => MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}
