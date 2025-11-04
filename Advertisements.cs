using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Timers;
using CounterStrikeSharp.API.Modules.Utils;
using Microsoft.Extensions.Logging;
using System.Text.Json.Serialization;

namespace Advertisements;

public class AdvertisementsConfig : BasePluginConfig
{
    [JsonPropertyName("Enabled")] public bool Enabled { get; set; } = true;
    [JsonPropertyName("IntervalSeconds")] public float IntervalSeconds { get; set; } = 120.0f;
    [JsonPropertyName("RandomOrder")] public bool RandomOrder { get; set; } = false;
    [JsonPropertyName("ShowInCenter")] public bool ShowInCenter { get; set; } = false;
    [JsonPropertyName("Prefix")] public string Prefix { get; set; } = "[SERVER]";
    [JsonPropertyName("PrefixColor")] public string PrefixColor { get; set; } = "Green";
    
    [JsonPropertyName("Messages")] 
    public List<AdvertisementMessage> Messages { get; set; } = new()
    {
        new AdvertisementMessage 
        { 
            Text = "Bine ai venit pe server!",
            Color = "Gold"
        },
        new AdvertisementMessage 
        { 
            Text = "Viziteaza site-ul nostru: www.example.com",
            Color = "LightBlue"
        },
        new AdvertisementMessage 
        { 
            Text = "Respecta regulile serverului!",
            Color = "Yellow"
        },
        new AdvertisementMessage 
        { 
            Text = "Discord: discord.gg/example",
            Color = "Purple"
        }
    };
}

public class AdvertisementMessage
{
    [JsonPropertyName("Text")] public string Text { get; set; } = "";
    [JsonPropertyName("Color")] public string Color { get; set; } = "Default";
    [JsonPropertyName("Enabled")] public bool Enabled { get; set; } = true;
}

public class Advertisements : BasePlugin, IPluginConfig<AdvertisementsConfig>
{
    public override string ModuleName => "Advertisements";
    public override string ModuleVersion => "1.0.0";
    public override string ModuleAuthor => "sponex";
    public override string ModuleDescription => "Automatic timed advertisements in chat";

    public AdvertisementsConfig Config { get; set; } = new AdvertisementsConfig();

    public void OnConfigParsed(AdvertisementsConfig config)
    {
        Config = config;
    }

    public override void Load(bool hotReload)
    {
        Logger.LogInformation("===========================================");
        Logger.LogInformation("Advertisements v{Version} loaded!", ModuleVersion);
        Logger.LogInformation("Messages: {Count}", Config.Messages.Count(m => m.Enabled));
        Logger.LogInformation("Interval: {Interval}s", Config.IntervalSeconds);
        Logger.LogInformation("===========================================");

        if (Config.Enabled && Config.Messages.Any(m => m.Enabled))
        {
            AddTimer(Config.IntervalSeconds, ShowAdvertisement, TimerFlags.REPEAT);
            Logger.LogInformation("Advertisement timer started!");
        }
        else
        {
            Logger.LogWarning("Advertisements disabled or no messages configured!");
        }
    }

    private void ShowAdvertisement()
    {
        if (!Config.Enabled) return;

        var enabledMessages = Config.Messages.Where(m => m.Enabled).ToList();
        if (!enabledMessages.Any()) return;

        // Send all enabled messages to all players
        foreach (var player in Utilities.GetPlayers().Where(p => p.IsValid && !p.IsBot))
        {
            // Send each message line by line
            foreach (var message in enabledMessages)
            {
                string formattedMessage = $" {GetChatColorString(Config.PrefixColor)}{Config.Prefix}{ChatColors.Default} {GetChatColorString(message.Color)}{message.Text}";
                player.PrintToChat(formattedMessage);
            }
            
            if (Config.ShowInCenter && enabledMessages.Any())
            {
                player.PrintToCenter(enabledMessages.First().Text);
            }
        }

        Logger.LogInformation("Advertisement shown: {Count} messages", enabledMessages.Count);
    }

    private string GetChatColorString(string colorName)
    {
        switch (colorName.ToLower())
        {
            case "default": return $"{ChatColors.Default}";
            case "white": return $"{ChatColors.White}";
            case "red": return $"{ChatColors.Red}";
            case "green": return $"{ChatColors.Green}";
            case "blue": return $"{ChatColors.Blue}";
            case "yellow": return $"{ChatColors.Yellow}";
            case "purple": return $"{ChatColors.Purple}";
            case "gold": return $"{ChatColors.Gold}";
            case "lightblue": return $"{ChatColors.LightBlue}";
            case "orange": return $"{ChatColors.Orange}";
            case "lime": return $"{ChatColors.Lime}";
            case "grey": return $"{ChatColors.Grey}";
            default: return $"{ChatColors.Default}";
        }
    }
}
