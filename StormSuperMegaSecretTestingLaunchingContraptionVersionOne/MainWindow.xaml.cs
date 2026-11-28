using System.Text;
using System.Windows;
using StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class;

namespace StormSuperMegaSecretTestingLaunchingContraptionVersionOne
{
    // storing my ideas for the launcher here.
    // - Do some kind of check to see if it's deprecated or not. We know this launcher will never be permanent so might aswell plan it's funeral in advance.
    // Have an intro animation rather than loading, I don't know I pictured it and thought it'd be cool

    public partial class MainWindow : Window
    {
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
    }
}