using Newtonsoft.Json;
using StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using static StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class.Config.BackendConfiguration;
using static StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class.Models.AccountModels;
using static StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class.Models.LauncherModels;

namespace StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class.Services
{
    public class BackendService
    {
        private static readonly HttpClient _httpClient = new();

        public static async Task<bool> GetDeprecationStatus()
        {
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, $"{LauncherServiceUrl}/api/deprecationstatus");
                request.Headers.Authorization = new AuthenticationHeaderValue("Basic", BackendAuthClient);
                var data = await SendAsync<DeprecationStatusResponse>(request, "Deprecation check");
                return data.deprecated;
            }
            catch (Exception)
            {
                Logger.Log($"[BackendService] An exception occured while checking deprecation status. Assuming deprecated.");
                return true;
            }
        }

        public static async Task<AccountModel> GetAccount(string accessToken, string accountId)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{AccountServiceUrl}/api/public/account/{accountId}");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            return await SendAsync<AccountModel>(request, "Account data");
        }

        public static async Task<ExchangeResponse> GetExchangeCode(string accessToken)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{AccountServiceUrl}/api/oauth/exchange");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            return await SendAsync<ExchangeResponse>(request, "Exchange code");
        }

        public static async Task KillSession(string accessToken, string tokenToKill)
        {
            using var request = new HttpRequestMessage(HttpMethod.Delete, $"{AccountServiceUrl}/api/oauth/sessions/kill/{tokenToKill}");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            await SendAsync(request, "Kill session");
        }

        public static async Task<LightswitchReponse> GetLightswitchForService(string accessToken, string service)
        {
            Logger.Log($"[App] Getting lightswitch status for service {service}");
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{LightswitchServiceUrl}/{service}/status");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            return await SendAsync<LightswitchReponse>(request, "Lightswitch");
        }

        public static async Task<AccountMetadataModel> GetAccountMetadata(string accessToken, string accountId)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{AccountServiceUrl}/api/public/account/metadata/{accountId}");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            return await SendAsync<AccountMetadataModel>(request, "Account metadata");
        }

        public static async Task<OAuthTokenModel> OAuth2Login(string grant_type, Dictionary<string, string>? fields = null)
        {
            Logger.Log("[App] Sending login request to backend.");

            var form = new Dictionary<string, string>(fields ?? new())
            {
                ["grant_type"] = grant_type
            };

            using var request = new HttpRequestMessage(HttpMethod.Post, $"{AccountServiceUrl}/api/oauth/token");
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", BackendAuthClient);
            request.Content = new FormUrlEncodedContent(form);

            return await SendAsync<OAuthTokenModel>(request, "Login");
        }

        #region Helper methods with error parsing

        private static async Task<string> SendAsync(HttpRequestMessage request, string context)
        {
            Logger.Log($"[HTTP] Sending request to {request.RequestUri}");
            HttpResponseMessage response;
            try
            {
                response = await _httpClient.SendAsync(request);
            }
            catch (HttpRequestException ex)
            {
                throw new BackendException("Couldn't connect to the backend, check your internet connection.", ex);
            }
            catch (TaskCanceledException ex)
            {
                throw new BackendException("The backend took too long to respond.", ex);
            }

            using (response)
            {
                string body = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                    return body;

                Logger.Log($"[BackendService] {context} request status {response.StatusCode}, attempting to parse error message...");

                ErrorMessage? error = TryParseError(body);
                var exception = new BackendException(response.StatusCode, error, body);

                Logger.Log(error != null
                    ? $"[BackendService] {context} failed: {exception}"
                    : $"[BackendService] {context} failed and the error body couldn't be parsed: {body}");

                throw exception;
            }
        }

        private static ErrorMessage? TryParseError(string body)
        {
            if (string.IsNullOrWhiteSpace(body))
                return null;

            try
            {
                var error = JsonConvert.DeserializeObject<ErrorMessage>(body);

                // valid json but not our message, fuck it off
                if (error == null || (error.errorMessage == null && error.errorCode == null && error.numericErrorCode == null))
                    return null;

                return error;
            }
            catch (JsonException)
            {
                return null;
            }
        }

        private static async Task<T> SendAsync<T>(HttpRequestMessage request, string context)
        {
            string body = await SendAsync(request, context);

            try
            {
                return JsonConvert.DeserializeObject<T>(body) ?? throw new BackendException($"{context}: the backend returned an empty response.");
            }
            catch (JsonException ex)
            {
                throw new BackendException($"{context}: the backend returned an unexpected response.", ex);
            }
        }

        #endregion
    }
}
