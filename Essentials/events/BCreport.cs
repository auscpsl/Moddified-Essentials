using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.CustomHandlers;
using LabApi.Features.Console;
using LabApi.Features.Wrappers;

namespace Essentials.Events
{
    internal class BCreport : CustomEventsHandler
    {
        public override void OnPlayerReportedPlayer(PlayerReportedPlayerEventArgs ev)
        {
            BroadcastReport(ev.Player, ev.Target, ev.Reason);
            base.OnPlayerReportedPlayer(ev);
        }

        public override void OnPlayerReportedCheater(PlayerReportedCheaterEventArgs ev)
        {
            BroadcastReport(ev.Player, ev.Target, ev.Reason);
            base.OnPlayerReportedCheater(ev);
        }

        private static void BroadcastReport(Player reporter, Player target, string reason)
        {
            if (reporter == null || target == null)
            {
                Logger.Debug("One or both players in the report are null.");
                return;
            }

            var config = Plugins.Singleton.Config;
            string message = config.Language == "en" ? $"<color=red>{reporter.Nickname}</color> <color=yellow>reported</color> <color=red>{target.Nickname}</color> <color=yellow>for</color> <color=red>{reason}</color>" : $"<color=red>{reporter.Nickname}</color> <color=yellow>пожаловался на</color> <color=red>{target.Nickname}</color> <color=yellow>за</color> <color=red>{reason}</color>";

            foreach (Player p in Player.List)
            {
                if (PermissionsHandler.IsPermitted(p.ReferenceHub.serverRoles.Permissions, PlayerPermissions.AdminChat) == true)
                {
                    p.SendBroadcast(message, 9);
                }
            }
        }
    }
}
