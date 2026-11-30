using StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class;
using StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class.Services;
using System;
using System.Collections.Generic;
using System.IO;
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
using static System.Collections.Specialized.BitVector32;
using Microsoft.WindowsAPICodePack.Dialogs;
using StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Dialogs;
using StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class.Launching;

namespace StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Pages
{
    /// <summary>
    /// Interaction logic for HomeScreen.xaml
    /// </summary>
    public partial class HomeScreen : Page
    {
        private static string? FortniteExecutablePath {  get; set; }
        private static string? FortniteInstallationPath {  get; set; }
        private static bool? IsFortniteInstallationValid {  get; set; }
        private static bool Banned {  get; set; }
        private static bool ServersOnline {  get; set; }
        private AuthSession? _session { get; set; }

        public HomeScreen()
        {
            InitializeComponent();

            _session = AuthSessionManager.Current;
            if (_session == null) return;

            SetUser();
            DisableLaunchButton("Busy"); // don't let them click Launch before the ban check finishes

            Loaded += async (s, e) =>
            {
                var animation = Task.WhenAll(
                    Animations.AnimateTranslateY(HomeTranslate, -200, 0, 0.7, easingFunction: new CubicEase { EasingMode = EasingMode.EaseOut }),
                    Animations.FadeIn(HomeStackPanel, 0.8)
                );

                await CheckLightswitchAsync();
                VerifyGamePath(); // run after we set Banned since it uses it

                // game may still be running from before we navigated here
                if (GameLauncher.IsRunning) DisableLaunchButton("Running");

                await animation;
            };

            // GameLauncher is static, so unsubscribe when the page goes away or this page leaks
            GameLauncher.GameExited += OnGameExited;
            Unloaded += (s, e) => GameLauncher.GameExited -= OnGameExited;
        }

        private void OnGameExited(object? sender, int exitCode)
        {
            // puts the button back to Launch Game / Import Game / Banned / Under Maintenance as appropriate
            VerifyGamePath();
        }

        private async Task CheckLightswitchAsync()
        {
            try
            {
                var lightswitchData = await BackendService.GetLightswitchForService(_session!.LoginSession.access_token, "fortnite");
                Banned = lightswitchData?.banned ?? false;
                bool isUp = lightswitchData?.IsUp ?? false;

                if (Banned)
                {
                    Logger.Log("[Home] This player is banned, disabling launch button to prevent sign-in.");
                    DisableLaunchButton("Banned");
                }

                Logger.Log($"[Home] Fortnite status is {lightswitchData?.status}.");

                if (isUp)
                {
                    ServersOnline = true;
                    LightswitchStatus.Text = "Online";
                    LightswitchStatus.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#27ea00"));
                }
                else
                {
                    DisableLaunchButton("Under Maintenance");
                    ServersOnline = false;
                }

                // for incoming downtime.
                if (lightswitchData?.timeToShutdownMs != null)
                {

                }
            }
            catch (Exception ex)
            {
                Logger.Log($"[Home] Lightswitch check failed. {ex.Message}");
            }
        }

        private void SetUser()
        {
            Logger.Log($"[Home] Set username to {_session!.Account!.displayName!}");
            UsernameText.Text = _session.Account!.displayName!;
            RenderOptions.SetBitmapScalingMode(CosmeticImageBrush, BitmapScalingMode.HighQuality);

            Logger.Log("[Home] Attempting to load avatar");
            LoadAvatar(_session.Metadata?.userAvatar ?? "https://fortnite-api.com/images/cosmetics/br/cid_039_athena_commando_f_disco/icon.png");
        }

        private bool VerifyGamePath()
        {
            if (Banned || !ServersOnline) return false; // don't wanna load the path if player is banned, it'll override the button state and make it seem like they can launch.

            Logger.Log("[Home] Checking for an already imported game installation...");

            string gamePath = Registry.FetchKey("FortnitePath");

            if (gamePath == null)
            {
                IsFortniteInstallationValid = false;
                EnableLaunchButton("Import Game");
                Logger.Log("[App] No game installation has been saved yet.");
                return false;
            }

            Logger.Log($"[Home] Imported Fortnite installation is at {gamePath}, checking if the build is valid.");

            string executablePath = Path.Combine(gamePath, "FortniteGame\\Binaries\\Win64\\FortniteClient-Win64-Shipping.exe");
            string paksPath = Path.Combine(gamePath, "FortniteGame\\Content\\Paks");

            if (!File.Exists(executablePath) || !Directory.Exists(paksPath))
            {
                IsFortniteInstallationValid = false;
                EnableLaunchButton("Import Game");
                Logger.Log("[Home] The imported installation is corrupted or incomplete.");
                return false;
            }

            Logger.Log("[Home] Imported installation is valid, game is ready to launch.");

            IsFortniteInstallationValid = true;
            FortniteInstallationPath = gamePath;
            FortniteExecutablePath = executablePath;

            EnableLaunchButton("Launch Game");

            return true;
        }

        private async void LaunchGame_Click(object sender, RoutedEventArgs e)
        {
            if (IsFortniteInstallationValid == false)
            {
                DisableLaunchButton("Waiting...");

                using (var folderDialog = new CommonOpenFileDialog())
                {
                    folderDialog.IsFolderPicker = true;
                    folderDialog.Title = "Select a valid path to a Fortnite directory.";

                    if (folderDialog.ShowDialog() == CommonFileDialogResult.Ok)
                    {
                        string importDirectory = folderDialog.FileName;

                        if (Directory.Exists(importDirectory))
                        {
                            Registry.SaveKey("FortnitePath", importDirectory);
                            bool validPath = VerifyGamePath();

                            if (validPath)
                            {
                                await MessageDialog.Show("Successfully imported build", "You can now launch Fortnite, have fun!", "Ok");
                            }
                            else
                            {
                                await MessageDialog.Show("This build is not valid.", "You imported an invalid build, verify it is intact and that you are selecting the folder containing FortniteGame and Engine and try again.", "Ok");
                            }
                        }
                        else
                        {
                            Logger.Log("[Home] Invalid directory!");
                        }
                    }
                    else
                    {
                        Logger.Log("[Home] Path selection was cancelled!");
                    }
                }
            }
            else
            {
                if (_session == null || FortniteInstallationPath == null)
                {
                    // logout
                    return;
                }

                DisableLaunchButton("Busy");

                try
                {
                    var exchangeCodeResponse = await BackendService.GetExchangeCode(_session.LoginSession.access_token);

                    if (exchangeCodeResponse == null || exchangeCodeResponse.code == null)
                    {
                        await MessageDialog.Show("Cannot launch.", "Backend did not return an authentication code to use at launch time.");
                        VerifyGamePath();
                        return;
                    }

                    var result = await GameLauncher.LaunchAsync(FortniteInstallationPath, exchangeCodeResponse.code);

                    if (!result.Success)
                    {
                        await MessageDialog.Show(result.Title, $"{result.Message}\n\nError code: {result.Code}");
                        VerifyGamePath();
                        return;
                    }

                    DisableLaunchButton("Running"); // OnGameExited puts it back
                }
                catch (Exception ex)
                {
                    Logger.Log($"[Home] Launch failed: {ex}");
                    await MessageDialog.Show("Cannot launch.", "An exception occured during launch, if it persists, contact support.");
                    VerifyGamePath();
                }
            }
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
            CosmeticImageBrush.ImageSource = Config.DefaultAvatar;

            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
                return;

            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, uri);
                //request.Headers.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/158.0.0.0 Safari/537.36"); // fort api not allowing the default ua for .net apps ? override it with chrome one ig

                using var response = await HttpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();

                using var stream = await response.Content.ReadAsStreamAsync();

                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.StreamSource = stream;
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                bitmap.Freeze();

                Logger.Log("[Home] Set cosmetic avatar successfully.");
                CosmeticImageBrush.ImageSource = bitmap;
            }
            catch (Exception ex)
            {
                CosmeticImageBrush.ImageSource = Config.DefaultAvatar;
                Logger.Log($"[Home] FortniteAPI did not return a valid cosmetic image, using fallback. {ex.Message}");
            }
        }
    }
}
