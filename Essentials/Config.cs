using System.ComponentModel;

namespace Essentials
{
    internal class Config
    {
        [Description("Check for a new plugin version on startup?")]
        public bool Check { get; set; } = true;

        [Description("Enable godmode for players in the Tutorial role?")]
        public bool GodmodeTutorial { get; set; } = false;

        [Description("Automatically disable friendly fire on round end? Not recommended if your server already has friendly fire enabled.")]
        public bool AutoFriendlyFireToggle { get; set; } = false;

        [Description("Broadcast player reports to staff with the ranks listed below?")]
        public bool BroadcastReportEnabled { get; set; } = false;

        [Description("Save the Overwatch and hidden-tag state of players between rounds?")]
        public bool SaveOverwatchTag { get; set; } = false;

        [Description("Enable AntiSCP (prevents 173 and 096 from targeting players in the Tutorial role)?")]
        public bool AntiScp { get; set; } = false;

        [Description("Discord webhook URL used by the Log command (if left as the default placeholder, the command will not send anything).")]
        public string DiscordWebhook { get; set; } = "https://discord.com/api/webhooks/ADD_YOUR_URL";

        [Description("Discord webhook style (\"embed\" or \"text\").")]
        public string DiscordWebhookStyle { get; set; } = "text";

        [Description("Log bans and warns to Discord?")]
        public bool LogAutobanEnabled { get; set; } = false;

        [Description("Discord webhook URL used for ban and warn logs (if left as the default placeholder, nothing will be sent).")]
        public string DiscordWebhookAutobanWarn { get; set; } = "https://discord.com/api/webhooks/ADD_YOUR_URL";

        [Description("Plugin language (\"en\" or \"ru\").")]
        public string Language { get; set; } = "en";

        [Description("Custom embed color for Discord webhooks (decimal RGB value).")]
        public int Color { get; set; } = 2031871;
        [Description("Additional info for bans.")]
        public string Add_Info_Ban { get; set; } = "<color=yellow>For an appeal, you can contact the Discord server in ServerInfo.</color>";
    }
}
