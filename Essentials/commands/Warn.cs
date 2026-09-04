using CommandSystem;
using Essentials.Events;
using Essentials.Services;
using LabApi.Features.Wrappers;
using System;
using System.Linq;

namespace Essentials.Commands
{
    internal class Warn : ICommand
    {
        public static Warn Instance { get; } = new Warn();
        public string Command => "Warn";
        public string[] Aliases => new[] { "W" };
        public string Description => "Warning User for breaking rules";

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            var config = Plugins.Singleton.Config;
            bool isEnglish = config.Language == "en";
            if (!sender.CheckPermission(PlayerPermissions.Overwatch))
            {
                response = isEnglish ? "You don't have permission to use this command! (Permission name: Overwatch)" : "У вас нет разрешения на эту команду! (Название разрешения: Overwatch)";
                return false;
            }
            if (arguments.Count < 2)
            {
                response = isEnglish ? "Usage: Warn <PlayerID> <message>" : "Используйте так: Warn <ID игрока> <сообщение>";
                return false;
            }
            if (!int.TryParse(arguments.At(0), out int playerId))
            {
                response = isEnglish ? "Invalid player ID provided." : "Недействительное ID игрока.";
                return false;
            }
            Player player = Player.Get(playerId);
            if (player == null)
            {
                response = isEnglish ? $"No player found with ID: {playerId}" : $"Игрок с таким ID не найден: {playerId}";
                return false;
            }

            string message = string.Join(" ", arguments.Skip(1));
            var serverName = BanLog.CleanServerName(ServerConsole.ServerName);

            var playerSender = Player.Get(sender);
            string senderNickname = playerSender == null || string.IsNullOrEmpty(playerSender.Nickname) ? "Console" : $"{playerSender.Nickname} ({playerSender.UserId}, {playerSender.IpAddress}) ";

            player.SendBroadcast($"<color=red>{(isEnglish ? "You received a warn for " : "Вы получили предупреждение за ")}{message}</color>", 5);

            string logMessage = $"1. {serverName} \n 2. {player.Nickname}, {player.UserId}, {player.IpAddress} \n 3. {(isEnglish ? "received a warning for " : "получил предупреждение за ")}{message}";

            DiscordWebhookSender.SendFireAndForget(webhookUrl: config.DiscordWebhookAutobanWarn, un: senderNickname, title: "Warn", plainMessage: logMessage, webhookStyle: config.DiscordWebhookStyle, embedColor: config.Color);

            response = isEnglish ? "Warn issued!" : "Предупреждение выдано!";
            return true;
        }
    }
}