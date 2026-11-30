using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class
{
    public class Config
    {
        public class BackendConfiguration
        {
            public static string BackendAuthClient = "Y20zTGVIWFVxekdScHVkcTBYMXNTVjVBMjNmWlB4bnE6d1Y1TWVrZXdaR2FaMlF0a3FtS1dUam5OZjdSVUp2cmQ="; // cm3LeHXUqzGRpudq0X1sSV5A23fZPxnq:wV5MekewZGaZ2QtkqmKWTjnNf7RUJvrd

            public static string AccountServiceUrl = "http://localhost:7000/account";
            public static string LauncherServiceUrl = "http://localhost:7000/launcher";
            public static string LightswitchServiceUrl = "http://localhost:7000/lightswitch/api/service";
        }

        public static readonly BitmapImage DefaultAvatar = new(new Uri("pack://application:,,,/Content/UI/FallbackCosmetic.png"));
    }
}
