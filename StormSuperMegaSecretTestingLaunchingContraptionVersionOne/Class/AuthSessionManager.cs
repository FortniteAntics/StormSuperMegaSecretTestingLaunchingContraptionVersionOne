using StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class.Models.AccountModels;

namespace StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class
{
    public static class AuthSessionManager
    {
        public static AuthSession? Current { get; private set; }
        public static bool HasSession => Current != null;
        public static bool IsAuthenticated => Current?.IsInitialized == true && Current.IsSessionActive;

        public static async Task<bool> StartSessionAsync(OAuthTokenModel loginData, Func<string, Task>? reportStatus = null)
        {
            EndSession();

            var session = new AuthSession(loginData);

            try
            {
                if (!await session.InitializeAsync(reportStatus))
                {
                    session.Dispose();
                    return false;
                }

                Current = session;

                return true;
            }
            catch
            {
                session.Dispose();
                throw;
            }
        }

        public static async Task SignOutAsync()
        {
            var session = Current;
            EndSession();
            Registry.DeleteKey("SessionRefreshToken");

            if (session != null)
            {
                try { await BackendService.KillSession(session.LoginSession.access_token, session.LoginSession.access_token); } 
                catch (Exception ex) { Logger.Log($"[Auth] Failed to kill session on backend, reason is: {ex.Message}. continuing anyway."); }
            }
        }

        public static void EndSession()
        {
            var session = Current;
            Current = null;
            session?.Dispose();
        }
    }
}
