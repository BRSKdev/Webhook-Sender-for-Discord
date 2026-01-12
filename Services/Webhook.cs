using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Webhook_Sender.Services
{
    public class WebhookEntry
    {
        public string Name { get; set; } = "";
        public string Url { get; set; } = "";
    }

    public static class Webhook
    {
        private static readonly string BasePath =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "BRSK",
                "WebhookSender"
            );

        private static readonly string FilePath =
            Path.Combine(BasePath, "webhooks.json");

        public static List<WebhookEntry> Load()
        {
            EnsureDirectory();

            if (!File.Exists(FilePath))
                return new List<WebhookEntry>();

            var json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<List<WebhookEntry>>(json)
                   ?? new List<WebhookEntry>();
        }

        public static void Save(List<WebhookEntry> webhooks)
        {
            EnsureDirectory();

            var json = JsonSerializer.Serialize(
                webhooks,
                new JsonSerializerOptions { WriteIndented = true }
            );

            File.WriteAllText(FilePath, json);
        }

        private static void EnsureDirectory()
        {
            if (!Directory.Exists(BasePath))
                Directory.CreateDirectory(BasePath);
        }
    }
}
