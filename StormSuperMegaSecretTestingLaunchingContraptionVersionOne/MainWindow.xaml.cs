using System.Text;
using System.Windows;
using StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class;
using StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Pages;

namespace StormSuperMegaSecretTestingLaunchingContraptionVersionOne
{
    public partial class MainWindow : Window
    {
        private bool _closingSettings;

        public MainWindow()
        {
            InitializeComponent();

            Navigation.Navigating += (s, e) =>
            {
                Logger.Log($"[Navigation] Navigating to {e.Content?.GetType().Name}");
            };
        }

        public void Close_Click(object sender, RoutedEventArgs e)
        {
            // add session cleanup + token kill here.
            Application.Current.Shutdown();
        }

        private void Minimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void Window_Drag(object sender, RoutedEventArgs e)
        {
            this.DragMove();
        }

        private async void Settings_Click(object sender, RoutedEventArgs e)
        {
            if (_closingSettings)
                return;

            if (Overlays.Content is Settings settings)
            {
                _closingSettings = true;

                await settings.CloseSettings();

                Overlays.Content = null;
                while (Overlays.CanGoBack)
                    Overlays.RemoveBackEntry();

                _closingSettings = false;
            }
            else
            {
                Overlays.Navigate(new Pages.Settings());
            }
        }
    }
}