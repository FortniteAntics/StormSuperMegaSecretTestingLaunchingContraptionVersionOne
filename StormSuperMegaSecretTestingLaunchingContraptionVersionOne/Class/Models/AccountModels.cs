using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class.Models
{
    public class AccountModels
    {
        public class OAuthTokenModel
        {
            [JsonProperty(Required = Required.Always)]
            public string access_token { get; set; }
            public string? account_id { get; set; }

            [JsonProperty(Required = Required.Always)]
            public string client_id { get; set; }

            [JsonProperty(Required = Required.Always)]
            public string client_service { get; set; }
            public string? displayName { get; set; }

            [JsonProperty(Required = Required.Always)]
            public DateTime expires_at { get; set; }

            [JsonProperty(Required = Required.Always)]
            public int expires_in { get; set; }

            public int? refresh_expires { get; set; }
            public DateTime? refresh_expires_at { get; set; }
            public string? refresh_token { get; set; }
        }

        // missing lots of fields, all i care about are these ones.
        public class OAuthVerifyModel
        {
            [JsonProperty(Required = Required.Always)]
            public string account_id { get; set; }

            [JsonProperty(Required = Required.Always)]
            public string client_service { get; set; }

            [JsonProperty(Required = Required.Always)]
            public string client_id { get; set; }

            [JsonProperty(Required = Required.Always)]
            public int expires_in { get; set; }

            [JsonProperty(Required = Required.Always)]
            public DateTime expires_at { get; set; }

            [JsonProperty(Required = Required.Always)]
            public string display_name { get; set; }

            [JsonProperty(Required = Required.Always)]
            public string token { get; set; }
        }

        public class ExchangeResponse 
        {
            [JsonProperty(Required = Required.Always)]
            public string code { get; set; }

            [JsonProperty(Required = Required.Always)]
            public int expiresInSeconds { get; set; }

            [JsonProperty(Required = Required.Always)]
            public string creatingClientId { get; set; }
        }


        public class AccountModel
        {
            [JsonProperty(Required = Required.Always)]
            public string id { get; set; }

            [JsonProperty(Required = Required.Always)]
            public string email { get; set; }

            [JsonProperty(Required = Required.Always)]
            public string displayName { get; set; }

            public string? name { get; set; }
            public string? lastName { get; set; }
            public int? failedLoginAttempts { get; set; }
            public DateTime? lastLogin { get; set; }

            [JsonProperty(Required = Required.Always)]
            public int numberOfDisplayNameChanges { get; set; }

            public string? ageGroup { get; set; }
            public bool? headless { get; set; }
            public string? country { get; set; }
            public string? preferredLanguage { get; set; }

            [JsonProperty(Required = Required.Always)]
            public bool canUpdateDisplayName { get; set; }

            public bool? tfaEnabled { get; set; }
            public bool? emailVerified { get; set; }
            public bool? minorVerified { get; set; }
            public bool? minorExpected { get; set; }
            public string? minorStatus { get; set; }
            public bool? cabinedMode { get; set; }
            public bool? hasHashedEmail { get; set; }
        }
        public class AccountMetadataModel
        {
            [JsonProperty(Required = Required.Always)]
            public string userAvatar { get; set; }
            public string? equipped_character { get; set; }
            public string? character_rarity { get; set; }
            public int? book_level { get; set; }
            public int? level { get; set; }
            public int? powerLevel{ get; set; }
            public int? hoursAway { get; set; } // hours offline.
        }
    }
}
