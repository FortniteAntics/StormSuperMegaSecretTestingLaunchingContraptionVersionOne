using StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class;
using StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Printing;
using System.Runtime.CompilerServices;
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
using static StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class.Models.AccountModels;
using static StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class.Services.BackendService;
using static StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class.LoginFlow;

namespace StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Pages
{
    /// <summary>
    /// Interaction logic for LoginScreen.xaml
    /// </summary>
    public partial class LoginScreen : Page
    {
        public LoginScreen(bool tryAutoLogin = false)
        {
            InitializeComponent();
            LoginStack.Opacity = 0; // set the opacity here so when TryAutoLoginAsync runs you don't see the login stack flash for a moment.

            Loaded += async (s, e) =>
            {
                if (tryAutoLogin && await TryAutoLoginAsync())
                    return;

                await Task.WhenAll(
                    Animations.AnimateTranslateY(LoginTranslate, -200, 0, 0.70, easingFunction: new CubicEase { EasingMode = EasingMode.EaseOut }),
                    Animations.FadeIn(LoginStack, 1)
                );
            };
        }

        private async Task<bool> TryAutoLoginAsync()
        {
            string? token = Registry.FetchKey("SessionRefreshToken");
            if (string.IsNullOrEmpty(token)) return false;

            try
            {
                var loginResponse = await OAuth2Login("refresh_token", new()
                {
                    ["refresh_token"] = token,
                    ["token_type"] = "eg1"
                });

                if (!IsValid(loginResponse)) throw new Exception("Refresh response missing fields.");

                await CompleteLoginAsync(loginResponse, p => NavigationService.Navigate(p));
                return true;
            }
            catch (Exception ex)
            {
                Logger.Log($"[Login] Auto-login failed, showing login screen. {ex.Message}");
                Registry.DeleteKey("SessionRefreshToken"); // delete old session so if we close the launcher here or it crashes it doesn't try the old token again.
                return false;
            }
        }

        private async void LoginWithEmail_Click(object sender, RoutedEventArgs e)
        {
            LoginWithEmailButton.IsEnabled = false;

            if ((EmailBox.Text.Contains("@") && EmailBox.Text.Length >= 6) && PasswordBox.Password.Length >= 1)
            {
                Logger.Log("[Login] User is choosing to sign in with email & password.");

                OAuthTokenModel loginResponse;

                try
                {
                    loginResponse = await OAuth2Login("password", new()
                    {
                        ["username"] = EmailBox.Text,
                        ["password"] = PasswordBox.Password,
                        ["token_type"] = "eg1"
                    });

                    if (!IsValid(loginResponse)) throw new Exception("Login response missing fields.");
                }
                catch (BackendException ex)
                {
                    await MessageDialog.Show("Login Failed", ex.Error?.errorMessage ?? "Something went wrong during login.", "Ok");
                    Logger.Log($"[Login] {ex}");
                    LoginWithEmailButton.IsEnabled = true;
                    return;
                }

                Logger.Log("[Login] Backend returned valid info, starting a login session.");
                await DoVisualStuffLol();

                var loading = new Pages.Loading($"Welcome back, {loginResponse.displayName}", "Starting a login session, please wait...");
                NavigationService.Navigate(loading);

                try
                {
                    bool sessionStarted = await AuthSessionManager.StartSessionAsync(loginResponse, s => loading.SetStatusAsync(s));

                    if (!sessionStarted)
                    {
                        await loading.SetStatusAsync("Failed to start an authentication session!");
                        Logger.Log("[Login] Failed to start an authentication session!");
                        throw new Exception("Authentication session did not start correctly.");
                    }

                    await loading.SetStatusAsync("You're all signed in, welcome back to Storm!");

                    Logger.Log($"[Login] Logged in as {loginResponse.displayName} ({loginResponse.account_id})");

                    await loading.FinishAsync(new Pages.HomeScreen());
                }
                catch (Exception ex)
                {
                    Logger.Log($"[Login] An error occured while starting a login session. Exception: {ex.Message}");
                    await Task.Delay(2000); // wait 2 seconds before going back to the login screen so the !sessionStarted status can be read first.
                    await loading.FinishAsync(new Pages.LoginScreen());
                    await MessageDialog.Show("Login Failed", "Something went wrong while starting a login session. Please try again.", "Ok");
                }
            }

            LoginWithEmailButton.IsEnabled = true; // always reset the state
        }

        private async void CreateAccount_Click(object sender, RoutedEventArgs e)
        {
            await DoVisualStuffLol();
            NavigationService.Navigate(new Pages.CreateAccount());
        }

        private void TextValueChanged(object sender, RoutedEventArgs e)
        {
            if ((EmailBox.Text.Contains("@") && EmailBox.Text.Length >= 6) && PasswordBox.Password.Length >= 1)
            {
                LoginWithEmailButton.IsEnabled = true;
            }
            else
            {
                LoginWithEmailButton.IsEnabled = false;
            }
        }

        private async Task DoVisualStuffLol()
        {
            await Task.WhenAll(
                Animations.AnimateTranslateY(LoginTranslate, 0, -200, 0.60, easingFunction: new CubicEase { EasingMode = EasingMode.EaseIn }),
                Animations.FadeOut(LoginStack, 0.70)
            );
        }
    }
}
