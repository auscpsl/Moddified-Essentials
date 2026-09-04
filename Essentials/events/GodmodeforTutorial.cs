using PlayerRoles;
using LabApi.Events.CustomHandlers;
using LabApi.Events.Arguments.PlayerEvents;

namespace Essentials.Events
{
    internal class GodmodeForTutorial : CustomEventsHandler
    {
        public override void OnPlayerChangedRole(PlayerChangedRoleEventArgs ev)
        {
            ev.Player.IsGodModeEnabled = ev.NewRole.RoleTypeId == RoleTypeId.Tutorial;
            base.OnPlayerChangedRole(ev);
        }
    }
}
