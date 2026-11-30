using StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class;
using StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class.Launching;
using StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class.Services;
using StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Pages
{
    /// <summary>
    /// Interaction logic for Settings.xaml
    /// </summary>
    public partial class Settings : Page
    {
        private AuthSession? _session { get; set; }

        public Settings()
        {
            InitializeComponent();

            Loaded += async (s, e) =>
            {
                var animation = Task.WhenAll(
                    Animations.AnimateTranslateY(SettingsTranslate, -200, 0, 0.5, easingFunction: new CubicEase { EasingMode = EasingMode.EaseOut }),
                    Animations.FadeIn(SettingsGrid, 0.5)
                );

                await animation;
            };

            _session = AuthSessionManager.Current;
            if (_session == null) return;

            SetUser();
        }

        private void SetUser()
        {
            UsernameText.Text = _session!.Account!.displayName!;
            RenderOptions.SetBitmapScalingMode(CosmeticImageBrush, BitmapScalingMode.HighQuality);

            Logger.Log("[Home] Attempting to load avatar");
            LoadAvatar(_session.Metadata?.userAvatar ?? "https://fortnite-api.com/images/cosmetics/br/cid_039_athena_commando_f_disco/icon.png");
        }

        private static readonly HttpClient HttpClient = new();

        private async void LoadAvatar(string? url)
        {
            Logger.Log($"[Home] Avatar URL from backend is {url}");
            CosmeticImageBrush.ImageSource = Config.DefaultAvatar;

            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
                return;

            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, uri);

                using var response = await HttpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();

                using var stream = await response.Content.ReadAsStreamAsync();

                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.StreamSource = stream;
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                bitmap.Freeze();

                CosmeticImageBrush.ImageSource = bitmap;
            }
            catch (Exception ex)
            {
                CosmeticImageBrush.ImageSource = Config.DefaultAvatar;
                Logger.Log($"[Home] FortniteAPI did not return a valid cosmetic image, using fallback. {ex.Message}");
            }
        }

        public async Task CloseSettings()
        {
                double duration = Math.Max(0.15, 0.5 * SettingsGrid.Opacity);

                await Task.WhenAll(
                    Animations.AnimateTranslateY(SettingsTranslate, SettingsTranslate.Y, -200, duration, easingFunction: new CubicEase { EasingMode = EasingMode.EaseIn }),
                    Animations.FadeOut(SettingsGrid, duration, fromCurrent: true)
                );
        }

        private async void SignOut_Click(object sender, RoutedEventArgs e)
        {
            if (await MessageDialog.ShowYesNo("Sign out?", "Are you sure you want to sign out of Storm?"))
            {
                await AuthSessionManager.SignOutAsync();

                if (Application.Current.MainWindow is MainWindow mw)
                {
                    mw.Navigation.Navigate(new LoginScreen());

                    await CloseSettings();

                    if (NavigationService != null)
                        NavigationService.Content = null;
                }
            }
        }
    }
}
