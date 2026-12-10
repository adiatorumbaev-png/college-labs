using System;
using System.Windows;
using System.Windows.Threading;

namespace MyRecipes
{
    public partial class App : Application
    {
        public App()
        {
            DispatcherUnhandledException += App_DispatcherUnhandledException;
        }

        private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            ShowError("Произошла ошибка.", e.Exception);
            e.Handled = true;
        }

        // понятное сообщение вместо аварийного завершения
        public static void ShowError(string text, Exception ex)
        {
            MessageBox.Show(text + "\n\n" + ex.GetBaseException().Message, "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
