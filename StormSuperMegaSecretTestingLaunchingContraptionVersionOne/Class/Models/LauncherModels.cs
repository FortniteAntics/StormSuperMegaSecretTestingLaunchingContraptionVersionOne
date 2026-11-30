using Newtonsoft.Json;

namespace StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class.Models
{
    public class LauncherModels
    {
        public class DeprecationStatusResponse
        {
            public bool deprecated { get; set; }
        }

        public class LightswitchReponse
        {
            [JsonProperty(Required = Required.Always)]
            public string status { get; set; }

            [JsonIgnore]
            public bool IsUp => string.Equals(status, "UP", StringComparison.OrdinalIgnoreCase);

            [JsonProperty(Required = Required.Always)]
            public string message { get; set; }

            public string? maintenanceUrl { get; set; }

            [JsonProperty(Required = Required.Always)]
            public bool banned { get; set; }
            public int? timeToShutdownMs { get; set; }
        }
    }
}
