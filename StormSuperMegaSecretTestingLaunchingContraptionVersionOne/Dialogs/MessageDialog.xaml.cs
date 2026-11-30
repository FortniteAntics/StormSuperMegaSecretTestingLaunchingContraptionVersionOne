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

        private readonly TaskCompletionSource<bool> _closed = new();

        private MessageDialog(string header, string description, string buttonText, string? cancelText = null)
        {
            InitializeComponent();

            HeaderTextBlock.Text = header;
            DescriptionTextBlock.Text = description;
            ConfirmButton.Content = buttonText;

            if (cancelText != null)
            {
                CancelButton.Content = cancelText;
                CancelButton.Visibility = Visibility.Visible;

                // escape means "no" when there's a no button
                ConfirmButton.IsCancel = false;
                CancelButton.IsCancel = true;
            }

            Loaded += async (s, e) =>
            {
                ConfirmButton.Focus();
                await Animations.FadeIn(this, 0.2);
            };
        }

        public static async Task Show(string header, string description, string buttonText = "Ok")
        {
            await ShowInternal(new MessageDialog(header, description, buttonText));
        }

        /// <summary>Shows a dialog with two buttons. Returns true if the user picked yes, false if they picked no or pressed escape.</summary>
        public static Task<bool> ShowYesNo(string header, string description, string yesText = "Yes", string noText = "No")
        {
            return ShowInternal(new MessageDialog(header, description, yesText, noText));
        }

        private static async Task<bool> ShowInternal(MessageDialog dialog)
        {
            if (Application.Current.MainWindow is not MainWindow mainWindow)
                return false;

            await _queue.WaitAsync();
            try
            {
                var previousFocus = Keyboard.FocusedElement;

                mainWindow.DialogHost.Children.Add(dialog);

                bool result = await dialog._closed.Task;

                await Animations.FadeOut(dialog, 0.15);
                mainWindow.DialogHost.Children.Remove(dialog);

                previousFocus?.Focus();

                return result;
            }
            finally
            {
                _queue.Release();
            }
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e) => Close(true);

        private void CancelButton_Click(object sender, RoutedEventArgs e) => Close(false);

        private void Close(bool result)
        {
            ConfirmButton.IsEnabled = false;
            CancelButton.IsEnabled = false;
            _closed.TrySetResult(result);
        }
    }
}
