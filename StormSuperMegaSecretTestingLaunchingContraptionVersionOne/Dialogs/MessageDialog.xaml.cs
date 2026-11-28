using StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Dialogs
{
    public partial class MessageDialog : UserControl
    {
        // stops them from spamming the dialog and opening multiple at once
        private static readonly SemaphoreSlim _queue = new(1, 1);

        private readonly TaskCompletionSource _closed = new();

        private MessageDialog(string header, string description, string buttonText)
        {
            InitializeComponent();

            HeaderTextBlock.Text = header;
            DescriptionTextBlock.Text = description;
            ConfirmButton.Content = buttonText;

            Loaded += async (s, e) =>
            {
                ConfirmButton.Focus();
                await Animations.FadeIn(this, 0.2);
            };
        }

        public static async Task Show(string header, string description, string buttonText = "Ok")
        {
            if (Application.Current.MainWindow is not MainWindow mainWindow)
                return;

            await _queue.WaitAsync();
            try
            {
                var previousFocus = Keyboard.FocusedElement;

                var dialog = new MessageDialog(header, description, buttonText);
                mainWindow.DialogHost.Children.Add(dialog);

                await dialog._closed.Task;

                await Animations.FadeOut(dialog, 0.15);
                mainWindow.DialogHost.Children.Remove(dialog);

                previousFocus?.Focus();
            }
            finally
            {
                _queue.Release();
            }
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            ConfirmButton.IsEnabled = false;
            _closed.TrySetResult();
        }
    }
}
