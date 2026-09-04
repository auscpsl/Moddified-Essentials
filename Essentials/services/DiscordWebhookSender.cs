using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using LabApi.Features.Console;

namespace Essentials.Services
{
    internal static class DiscordWebhookSender
    {
        private static readonly HttpClient Client = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(20)
        };

        public static async Task<(bool sent, string error)> TrySendAsync(string webhookUrl, string un, string title, string plainMessage, string webhookStyle, int embedColor)
        {
            if (string.IsNullOrWhiteSpace(webhookUrl))
                return (false, "Webhook URL is empty.");

            try
            {
                var payload = new
                {
                    content = webhookStyle == "text" ? plainMessage : null,
                    username = un,
                    embeds = webhookStyle == "embed" ? new[] { new { title, description = $"```{plainMessage}```", color = embedColor } } : null
                };

                string json = JsonConvert.SerializeObject(payload);
                using (var httpContent = new StringContent(json, Encoding.UTF8, "application/json"))
                {
                    HttpResponseMessage response = await Client.PostAsync(webhookUrl, httpContent).ConfigureAwait(false);
                    if (!response.IsSuccessStatusCode)
                    {
                        return (false, $"Discord webhook responded with {(int)response.StatusCode} ({response.StatusCode}).");
                    }
                }

                return (true, null);
            }
            catch (OperationCanceledException)
            {
                return (false, "Discord webhook request timed out.");
            }
            catch (Exception e)
            {
                return (false, e.Message);
            }
        }

        public static void SendFireAndForget(string webhookUrl, string un, string title, string plainMessage, string webhookStyle, int embedColor)
        {
            _ = SendInternalAsync(webhookUrl, un, title, plainMessage, webhookStyle, embedColor);
        }

        private static async Task SendInternalAsync(string webhookUrl, string un, string title, string plainMessage, string webhookStyle, int embedColor)
        {
            var (sent, error) = await TrySendAsync(webhookUrl, un, title, plainMessage, webhookStyle, embedColor).ConfigureAwait(false);
            if (!sent)
            {
                Logger.Info($"Discord webhook not sent ({title}): {error}");
            }
        }
    }
}