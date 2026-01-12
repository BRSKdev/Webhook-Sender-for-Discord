using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Webhook_Sender.Services
{
    public class Sender
    {
        private readonly string _webhookUrl;

        public Sender(string webhookUrl)
        {
            _webhookUrl = webhookUrl;
        }

        public async Task SendMessage(string message, string? username, string? avatarUrl)
        {
            if (string.IsNullOrWhiteSpace(_webhookUrl))
                throw new ArgumentException("Webhook URL darf nicht leer sein!");

            var payload = new Dictionary<string, object>
            {
                { "content", message.Replace("\r\n", "\n") }
            };

            if (!string.IsNullOrWhiteSpace(username))
                payload["username"] = username;

            if (!string.IsNullOrWhiteSpace(avatarUrl))
                payload["avatar_url"] = avatarUrl;

            string json = JsonConvert.SerializeObject(payload);

            using (var client = new HttpClient())
            {
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                await client.PostAsync(_webhookUrl, content);
            }
        }

    }
}
