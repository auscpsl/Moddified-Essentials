using PlayerRoles;
using LabApi.Events.CustomHandlers;
using LabApi.Events.Arguments.PlayerEvents;
using System.Collections.Generic;
using LabApi.Features.Wrappers;

namespace Essentials.Events
{
    internal class AntiHandCuffs : CustomEventsHandler
    {
        private readonly List<Player> players = [];

        public override void OnPlayerCuffing(PlayerCuffingEventArgs ev)
        {
            if (players.Contains(ev.Target))
            {
                ev.IsAllowed = false;
            }
            base.OnPlayerCuffing(ev);
        }
        public override void OnPlayerChangedRole(PlayerChangedRoleEventArgs ev)
        {
            if (ev.NewRole.RoleTypeId is RoleTypeId.Tutorial && ev.ChangeReason is RoleChangeReason.RemoteAdmin)
            {
                if (!players.Contains(ev.Player))
                {
                    players.Add(ev.Player);
                }
            }
            else if (players.Contains(ev.Player))
            {
                players.Remove(ev.Player);
            }
            base.OnPlayerChangedRole(ev);
        }
        public override void OnServerWaitingForPlayers()
        {
            players.Clear();
            base.OnServerWaitingForPlayers();
        }
    }
}
