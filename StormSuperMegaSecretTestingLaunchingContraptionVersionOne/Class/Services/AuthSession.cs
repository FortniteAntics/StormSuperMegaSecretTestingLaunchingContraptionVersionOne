using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using static StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class.Models.AccountModels;

namespace StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class.Services
{
    public sealed class AuthSession : IDisposable
    {
        private readonly OAuthTokenModel _loginData;

        public AccountModel? Account { get; private set; }
        public AccountMetadataModel? Metadata { get; private set; }
        public bool IsInitialized { get; private set; }
        public bool IsSessionExpired => !_loginData.expires_at.HasValue || _loginData.expires_at.Value <= DateTime.UtcNow;
        public bool IsSessionActive => !IsSessionExpired;
        private bool _disposed;

        public AuthSession(OAuthTokenModel loginData)
        {
            ArgumentNullException.ThrowIfNull(loginData);

            if (string.IsNullOrWhiteSpace(loginData.access_token))
                throw new ArgumentException("Cannot start an authentication session, Access token is required!", nameof(loginData));

            if (string.IsNullOrWhiteSpace(loginData.account_id))
                throw new ArgumentException("Cannot start an authentication session, Account ID is required!", nameof(loginData));

            _loginData = loginData;
        }

        public async Task<bool> InitializeAsync(Func<string, Task>? reportStatus = null)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            Logger.Log("[AuthSession] Initializing authentication session...");

            if (reportStatus != null) await reportStatus.Invoke("Fetching your account information...");

            var accountTask = BackendService.GetAccount(_loginData.access_token!, _loginData.account_id!);
            var accountMetadataTask = BackendService.GetAccountMetadata(_loginData.access_token!, _loginData.account_id!);

            //var verificationTask = VerifyTokenAsync();

            await Task.WhenAll(
                accountTask,
                accountMetadataTask
                //verificationTask
            );

            Account = await accountTask;
            Metadata = await accountMetadataTask;

            SaveLoginSession(_loginData!.refresh_token!);

            IsInitialized = accountTask.Result != null && accountMetadataTask.Result != null && /*verificationTask.Result != null*/ true;
            return IsInitialized;
        }

        // did this in some bullshit .dat file before, don't care anymore. all you can do is the same stuff you would if you had the launcher anyway lol
        public void SaveLoginSession(string token)
        {
            Logger.Log($"[AuthSession] Saved this login sessions refresh token for next use.");
            Registry.SaveKey("SessionRefreshToken", token);
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true; 
        }
    }
}
