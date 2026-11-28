using StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class;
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
using System.IO;

namespace StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Pages
{
    /// <summary>
    /// Interaction logic for HomeScreen.xaml
    /// </summary>
    public partial class HomeScreen : Page
    {
        private static readonly BitmapImage DefaultAvatar = new(new Uri("pack://application:,,,/Content/UI/FallbackCosmetic.png"));
        private static string? FortniteExecutablePath {  get; set; }
        private static string? FortniteInstallationPath {  get; set; }
        private static bool? IsFortniteInstallationValid {  get; set; }

        public HomeScreen()
        {
            InitializeComponent();

            Logger.Log("[Home] Navigated to home, searching for game path...");
            VerifyGamePath();

            var session = AuthSessionManager.Current;

            if (session != null)
            {
                Logger.Log($"[Home] Set username to {session.Account!.displayName!}");
                UsernameText.Text = session.Account!.displayName!;
                RenderOptions.SetBitmapScalingMode(CosmeticImageBrush, BitmapScalingMode.HighQuality);

                Logger.Log("[Home] Attempting to load avatar");
                LoadAvatar(session.Metadata?.userAvatar ?? "https://fortnite-api.com/images/cosmetics/br/cid_039_athena_commando_f_disco/icon.png");
            }

            Loaded += async (s, e) =>
            {
                await Task.WhenAll(
                    Animations.AnimateTranslateY(HomeTranslate, -200, 0, 0.7, easingFunction: new CubicEase { EasingMode = EasingMode.EaseOut }),
                    Animations.FadeIn(HomeStackPanel, 0.8)
                );
            };
        }

        private void VerifyGamePath()
        {
            string gamePath = Registry.FetchKey("FortnitePath");

            if (gamePath == null)
            {
                IsFortniteInstallationValid = false;
                DisableLaunchButton("Import Game");
                Logger.Log("[App] No game installation has been saved yet.");
                return;
            }

            Logger.Log($"[Home] Imported Fortnite installation is at {gamePath}, checking if the build is valid.");

            string executablePath = Path.Combine(gamePath, "FortniteGame\\Binaries\\Win64\\FortniteClient-Win64-Shipping.exe");
            string paksPath = Path.Combine(gamePath, "FortniteGame\\Content\\Paks");

            if (!File.Exists(executablePath) || !Directory.Exists(paksPath))
            {
                IsFortniteInstallationValid = false;
                DisableLaunchButton("Import Game");
                Logger.Log("[Home] The imported installation is corrupted or incomplete.");
                return;
            }

            Logger.Log("[Home] Imported installation is valid, game is ready to launch.");

            IsFortniteInstallationValid = true;
            FortniteInstallationPath = gamePath;
            FortniteExecutablePath = executablePath;

            EnableLaunchButton("Launch Game");
        }

        private void LaunchGame_Click(object sender, RoutedEventArgs e)
        {
            //if (IsFortniteInstallationValid == false)
            //{
            //    HandleImport();
            //    return;
            //}

            
        }

        // helper functions for updating button state, easier than writing the same shit 50 times
        private void DisableLaunchButton(string text = "")
        {
            LaunchButton.IsEnabled = false;
            if (string.IsNullOrEmpty(text)) return;

            LaunchButton.Content = text;
        }

        private void EnableLaunchButton(string text = "")
        {
            LaunchButton.IsEnabled = true;
            if (string.IsNullOrEmpty(text)) return;

            LaunchButton.Content = text;
        }

        private static readonly HttpClient HttpClient = new();

        private async void LoadAvatar(string? url)
        {
            Logger.Log($"[Home] Avatar URL from backend is {url}");
            CosmeticImageBrush.ImageSource = DefaultAvatar;

            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
                return;

            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, uri);
                request.Headers.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/158.0.0.0 Safari/537.36"); // fort api not allowing the default ua for .net apps ? override it with chrome one ig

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
                CosmeticImageBrush.ImageSource = DefaultAvatar;
                Logger.Log($"[Home] FortniteAPI did not return a valid cosmetic image, using fallback. {ex.Message}");
            }
        }
    }
}
