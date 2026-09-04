using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Arguments.ServerEvents;
using LabApi.Events.CustomHandlers;
using LabApi.Features.Console;
using LabApi.Features.Wrappers;
using System;
using System.Collections.Generic;
using System.IO;

namespace Essentials.Events
{
    internal class Hide : CustomEventsHandler
    {
        public override void OnPlayerJoined(PlayerJoinedEventArgs ev)
        {
            try
            {
                var plugin = Plugins.Singleton;

                if (File.Exists(plugin.OverwatchSaveFile) && File.ReadAllText(plugin.OverwatchSaveFile).Contains(ev.Player.UserId))
                {
                    ev.Player.SetRole(PlayerRoles.RoleTypeId.Overwatch);
                }

                if (File.Exists(plugin.TagSaveFile) && File.ReadAllText(plugin.TagSaveFile).Contains(ev.Player.UserId))
                {
                    ev.Player.ReferenceHub.serverRoles.TryHideTag();
                }
            }
            catch (Exception e)
            {
                Logger.Debug($"Failed to restore saved Overwatch/tag state: {e.Message}");
            }
            base.OnPlayerJoined(ev);
        }

        public override void OnServerRoundEnded(RoundEndedEventArgs ev)
        {
            try
            {
                var plugin = Plugins.Singleton;
                var hideTagFilePath = plugin.TagSaveFile;
                var hideTagList = File.Exists(hideTagFilePath) ? new HashSet<string>(File.ReadAllLines(hideTagFilePath)) : new HashSet<string>();

                foreach (var player in Player.List)
                {
                    var userId = player.UserId;
                    if (player.ReferenceHub.serverRoles.HasBadgeHidden)
                        hideTagList.Add(userId);
                    else
                        hideTagList.Remove(userId);
                }

                File.WriteAllLines(hideTagFilePath, hideTagList);
            }
            catch (Exception e)
            {
                Logger.Debug($"Failed to save hidden-tag state: {e.Message}");
            }
            base.OnServerRoundEnded(ev);
        }

        public override void OnPlayerChangedRole(PlayerChangedRoleEventArgs ev)
        {
            try
            {
                var plugin = Plugins.Singleton;
                var overwatchFilePath = plugin.OverwatchSaveFile;
                var overwatchList = File.Exists(overwatchFilePath) ? new HashSet<string>(File.ReadAllLines(overwatchFilePath)) : new HashSet<string>();

                if (ev.Player.IsOverwatchEnabled)
                    overwatchList.Add(ev.Player.UserId);
                else
                    overwatchList.Remove(ev.Player.UserId);

                File.WriteAllLines(overwatchFilePath, overwatchList);
            }
            catch (Exception e)
            {
                Logger.Debug($"Failed to save Overwatch state: {e.Message}");
            }
            base.OnPlayerChangedRole(ev);
        }
    }
}
