using HarmonyLib;
using System.IO;
using System;
using Newtonsoft.Json.Linq;
using LabApi.Features.Console;
using LabApi.Loader.Features.Plugins;
using LabApi.Events.CustomHandlers;
using Essentials.Events;
using System.Net.Http;

namespace Essentials
{
    internal class Plugins : Plugin<Config>
    {
        public string OverwatchSaveFile;
        public string TagSaveFile;

        private static readonly Harmony HarmonyPatcher = new Harmony("Essentials.Github.SCPSL-Nexus");
        public static Plugins Singleton { get; private set; }

        public override string Name => "Essentials";

        public override string Description => "Add more admin commands";

        public override string Author => "SCPSL-Nexus";

        public override Version Version => new Version(1, 1, 6);

        public override Version RequiredApiVersion => new Version(1, 0, 0);
        public readonly AutoFriendlyFireToggle AutoFriendlyFireToggle = new AutoFriendlyFireToggle();
        public readonly BanLog BanLog = new BanLog();
        public readonly BCreport BCreport = new BCreport();
        public readonly GodmodeForTutorial GodmodeForTutorial = new GodmodeForTutorial();
        public readonly AntiHandCuffs AntiHandCuffs = new AntiHandCuffs();
        public readonly Hide Hide = new Hide();
        public readonly AntiSCPToggle AntiSCPToggle = new AntiSCPToggle();

        public override void Enable()
        {
            Singleton = this;

            Logger.Info($"Essentials {Version} created by SCPSL-Nexus");
            HarmonyPatcher.PatchAll();

            if (Config.GodmodeTutorial) CustomHandlersManager.RegisterEventsHandler(GodmodeForTutorial);
            if (Config.AutoFriendlyFireToggle) CustomHandlersManager.RegisterEventsHandler(AutoFriendlyFireToggle);
            if (Config.BroadcastReportEnabled) CustomHandlersManager.RegisterEventsHandler(BCreport);
            if (Config.LogAutobanEnabled) CustomHandlersManager.RegisterEventsHandler(BanLog);
            if (Config.SaveOverwatchTag) CustomHandlersManager.RegisterEventsHandler(Hide);
            if (Config.AntiScp) CustomHandlersManager.RegisterEventsHandler(AntiSCPToggle);
            CustomHandlersManager.RegisterEventsHandler(AntiHandCuffs);
            //if (Config.Check) IsUpdateAvailable();
            if (Config.SaveOverwatchTag) InitializeFiles();
        }

        public override void Disable()
        {
            if (Config.GodmodeTutorial) CustomHandlersManager.UnregisterEventsHandler(GodmodeForTutorial);
            if (Config.AutoFriendlyFireToggle) CustomHandlersManager.UnregisterEventsHandler(AutoFriendlyFireToggle);
            if (Config.BroadcastReportEnabled) CustomHandlersManager.UnregisterEventsHandler(BCreport);
            if (Config.LogAutobanEnabled) CustomHandlersManager.UnregisterEventsHandler(BanLog);
            if (Config.SaveOverwatchTag) CustomHandlersManager.UnregisterEventsHandler(Hide);
            if (Config.AntiScp) CustomHandlersManager.UnregisterEventsHandler(AntiSCPToggle);
            CustomHandlersManager.UnregisterEventsHandler(AntiHandCuffs);
        }

        private void InitializeFiles()
        {
            try
            {
                string path = Path.Combine(LabApi.Loader.Features.Paths.PathManager.Configs.ToString(), "Essentials-save");
                OverwatchSaveFile = Path.Combine(path, "overwatch.txt");
                TagSaveFile = Path.Combine(path, "tag.txt");

                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                if (!File.Exists(OverwatchSaveFile)) File.Create(OverwatchSaveFile).Close();
                if (!File.Exists(TagSaveFile)) File.Create(TagSaveFile).Close();
            }
            catch (Exception e)
            {
                Logger.Info($"Failed to initialize Essentials save files: {e.Message}");
            }
        }

        //public static bool IsUpdateAvailable()
        //{
        //    const string PluginVersion = "1.1.6";
        //    const string RepositoryUrl = "https://api.github.com/repos/SCP-SLEssentials-Team/SCPSL-Essentials/releases";

        //    try
        //    {
        //        using HttpClient client = new HttpClient();
        //        client.DefaultRequestHeaders.Add("User-Agent", "request");
        //        HttpResponseMessage response = client.GetAsync(RepositoryUrl).GetAwaiter().GetResult();
        //        if (!response.IsSuccessStatusCode)
        //        {
        //            Logger.Info("Failed to fetch release information from GitHub.");
        //            return false;
        //        }

        //        string json = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        //        JArray releases = JArray.Parse(json);

        //        foreach (JObject release in releases)
        //        {
        //            if (release["prerelease"] != null && (bool)release["prerelease"])
        //            {
        //                continue;
        //            }

        //            string version = release["tag_name"]?.ToString();
        //            if (!string.IsNullOrEmpty(version) && string.CompareOrdinal(version, PluginVersion) > 0)
        //            {
        //                Logger.Info($"New version available: {version}");
        //                return true;
        //            }
        //        }

        //        Logger.Info("Your version is up to date.");
        //        return false;
        //    }
        //    catch (Exception e)
        //    {
        //        Logger.Info($"An error occurred while checking for updates: {e.Message}");
        //        return false;
        //    }
        //}
    }
}
