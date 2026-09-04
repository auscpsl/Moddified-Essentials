using Essentials.Services;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.CustomHandlers;
using System;
using System.Text.RegularExpressions;

namespace Essentials.Events
{
    internal class BanLog : CustomEventsHandler
    {
        public static string CleanServerName(string rawName)
        {
            string cleanName = Regex.Replace(rawName ?? string.Empty, "<.*?>", string.Empty);
            int exiledIndex = cleanName.IndexOf("<color=#00000000>");
            if (exiledIndex >= 0)
            {
                cleanName = cleanName.Substring(0, exiledIndex);
            }
            cleanName = Regex.Replace(cleanName, "<.*?>", string.Empty);
            return cleanName.Trim();
        }

        private static string SanitizeForBanFile(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Replace("\r\n", " ").Replace("\n", " ").Replace("\r", " ").Replace(";", ",").Trim();
        }

        public override void OnPlayerBanning(PlayerBanningEventArgs ev)
        {
            ev.IsAllowed = false;

            var config = Plugins.Singleton.Config;
            var serverName = CleanServerName(ServerConsole.ServerName);
            bool isEnglish = config.Language == "en";

            string bannedNickname = ev.Player.Nickname ?? "Unknown";
            string bannedUserId = ev.Player.UserId ?? "Unknown";
            string bannedUserIp = ev.Player.IpAddress ?? "Unknown";

            string expiresReadable;
            long expiresTicks;

            if (ev.Duration <= 0)
            {
                expiresReadable = isEnglish ? "Permanent" : "Навсегда";
                expiresTicks = 0;
            }
            else
            {
                DateTime expireTime = DateTime.UtcNow.AddSeconds(ev.Duration);
                expiresReadable = expireTime.ToLocalTime().ToString("dd.MM.yyyy HH:mm");
                expiresTicks = expireTime.Ticks;
            }

            string issuerNickname = ev.Issuer == null || string.IsNullOrEmpty(ev.Issuer.Nickname)
                ? "Console"
                : $"{ev.Issuer.Nickname} ({ev.Issuer.UserId}, {ev.Issuer.IpAddress})";
            string issuerDisplay = ev.Issuer == null ? "Console" : ev.Issuer.Nickname;

            string originalReason = SanitizeForBanFile(ev.Reason);
            string addInfoBan = (config.Add_Info_Ban ?? string.Empty).Replace("\\n", "\n"); ;

            string playerBanMessage = isEnglish
                ? $"\n Banned by an employee: <color=red>{issuerDisplay}</color>\n Until: <color=red>{expiresReadable}</color>\n Reason: <color=red>{originalReason}</color>\n {addInfoBan}"
                : $"\n Вы были забанены сотрудником: <color=red>{issuerDisplay}</color>\n Бан истекает: <color=red>{expiresReadable}</color>\nПричина бана: <color=red>{originalReason}</color> \n <color=yellow>Если вы не согласны с вашим наказанием \n можете подать апелляцию в нашем Дискорд сервере \n Server Info -> Дискорд</color>";

            string safeFileReason = isEnglish ? $"{originalReason} | Banned by an employee: {issuerDisplay}" : $"{originalReason} | Вы были забанены сотрудником: {issuerDisplay}";

            ev.Player.Disconnect(playerBanMessage);

            var banDetails = new BanDetails
            {
                OriginalName = bannedNickname,
                Id = bannedUserId,
                Issuer = issuerNickname,
                Reason = safeFileReason,
                Expires = expiresTicks,
                IssuanceTime = DateTime.UtcNow.Ticks
            };

            BanHandler.IssueBan(banDetails, BanHandler.BanType.UserId);

            if (!string.IsNullOrEmpty(bannedUserIp) && bannedUserIp != "Unknown")
            {
                banDetails.Id = bannedUserIp;
                BanHandler.IssueBan(banDetails, BanHandler.BanType.IP);
            }

            string plainMessage = $"1. {serverName} \n 2. {bannedNickname}, {bannedUserId}, {bannedUserIp} \n 3. {originalReason}, до {expiresReadable}";

            DiscordWebhookSender.SendFireAndForget(webhookUrl: config.DiscordWebhookAutobanWarn, un: issuerNickname, title: "BanLog", plainMessage: plainMessage, webhookStyle: config.DiscordWebhookStyle, embedColor: config.Color);
        }
    }
}