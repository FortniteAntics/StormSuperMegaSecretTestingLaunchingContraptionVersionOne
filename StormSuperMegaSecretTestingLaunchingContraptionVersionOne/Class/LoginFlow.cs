using StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Dialogs;
using System.Windows.Controls;
using static StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class.Models.AccountModels;

namespace StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class
{
    // just means i don't have to repeat the same code 67 times, essentially a copy paste of what USED to be in login but you little reverse engineerers wouldn't know that because you never GOT it, haha
    public static class LoginFlow
    {
        public static bool IsValid(OAuthTokenModel loginRequest) => loginRequest.access_token != null && loginRequest.account_id != null && loginRequest.displayName != null && loginRequest.refresh_expires != null && loginRequest.refresh_expires_at != null && loginRequest.refresh_token != null;

        public static async Task CompleteLoginAsync(OAuthTokenModel loginResponse, Action<Page> navigate)
        {
            var loading = new Pages.Loading($"Welcome back, {loginResponse.displayName}", "Starting a login session, please wait...");
            navigate(loading);

            try
            {
                bool sessionStarted = await AuthSessionManager.StartSessionAsync(loginResponse, s => loading.SetStatusAsync(s));
                if (!sessionStarted)
                {
                    await loading.SetStatusAsync("Failed to start an authentication session!");
                    throw new Exception("Authentication session did not start correctly.");
                }

                await loading.SetStatusAsync("You're all signed in, welcome back to Storm!");
                Logger.Log($"[Login] Logged in as {loginResponse.displayName} ({loginResponse.account_id})");
                await loading.FinishAsync(new Pages.HomeScreen());
            }
            catch (Exception ex)
            {
                Logger.Log($"[Login] Error starting a login session: {ex.Message}");
                await Task.Delay(2000);
                await loading.FinishAsync(new Pages.LoginScreen());
                await MessageDialog.Show("Login Failed", "Something went wrong while starting a login session. Please try again.", "Ok");
            }
        }
    }
}