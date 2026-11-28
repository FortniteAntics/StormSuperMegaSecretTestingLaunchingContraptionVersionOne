using StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class;
using StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class.Services;
using StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Dialogs;
using System.Configuration;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using static StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class.Services.BackendService;

namespace StormSuperMegaSecretTestingLaunchingContraptionVersionOne
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public bool IsLauncherClientDeprecated { get; set; }
        protected override async void OnStartup(StartupEventArgs e)
        {
            Logger.Log("[App] Application started, issuing deprecation check.");
            IsLauncherClientDeprecated = await BackendService.GetDeprecationStatus();

            static void NavigateInMW(FrameworkElement page)
            {
                if (Application.Current.MainWindow is MainWindow mainWindow)
                {
                    mainWindow.Navigation.Content = page;
                }
            }

            if (IsLauncherClientDeprecated && Application.Current.MainWindow is MainWindow mainWindow)
            {
                Logger.Log("[BackendService] Deprecation request complete, launcher client is deprecated.");
                NavigateInMW(new Pages.LauncherSunset());
            }
            else
            {
                Logger.Log("[BackendService] Deprecation request complete, launcher client is not deprecated.");
                NavigateInMW(new Pages.LoginScreen(true));
                //NavigateInMW(new Pages.Loading("Welcome back, isaac", "Give us a moment while we load your account information."));
            }
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e) // for the passwordbox placeholder text style
        {
            if (sender is PasswordBox passwordBox && passwordBox.Template.FindName("Placeholder", passwordBox) is TextBlock placeholder)
            {
                placeholder.Visibility = passwordBox.SecurePassword.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
            }
        }
    }
}
