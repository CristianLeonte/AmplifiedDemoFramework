using System.Text.Json;

namespace AmplifiedDemoFramework.Configuration
{
    public class AppConfigReader
    {
        private static JsonElement _config;

        static AppConfigReader()
        {
            var json = File.ReadAllText("Configuration/AppSettings.json");
            _config = JsonSerializer.Deserialize<JsonElement>(json);
        }

        public static string Browser => _config.GetProperty("browser").GetString();
        public static string BaseUrl => _config.GetProperty("baseUrl").GetString();
        public static int ExplicitWait => _config.GetProperty("explicitWait").GetInt32();
        public static bool Headless => _config.GetProperty("headless").GetBoolean();
    }
}
