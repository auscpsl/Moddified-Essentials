using CommandSystem;
using Essentials.Services;
using LabApi.Features.Wrappers;
using System;

namespace Essentials.Commands
{
    internal class AdminLog : ICommand
    {
        public static AdminLog Instance { get; } = new AdminLog();
        public string Command { get; } = "Log";
        public string[] Aliases { get; } = { "L" };
        public string Description { get; } = "Logs for SCPSL";

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            var config = Plugins.Singleton.Config;

            if (config == null)
            {
                response = "Config is null!";
                return true;
            }

            bool isEnglish = config.Language == "en";

            if (!sender.CheckPermission(PlayerPermissions.Overwatch))
            {
                response = isEnglish ? "You don't have permission to use this command! (Permission name: Overwatch)" : "У вас нет разрешения на эту команду! (Название разрешения: Overwatch)";
                return false;
            }

            string message = string.Join(" ", arguments);
            var player = Player.Get(sender);
            string user = player == null || string.IsNullOrEmpty(player.Nickname) ? "Console" : $"{player.Nickname} ({player.UserId}, {player.IpAddress}) ";

            DiscordWebhookSender.SendFireAndForget(webhookUrl: config.DiscordWebhook, un: user, title: "Log", plainMessage: message, webhookStyle: config.DiscordWebhookStyle, embedColor: config.Color);

            response = isEnglish ? "Message is being sent!" : "Сообщение отправляется!";
            return true;
        }
    }
}