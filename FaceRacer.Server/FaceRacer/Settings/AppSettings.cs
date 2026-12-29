namespace FaceRacer.Settings;

public class AppSettings
{
    public string TelegramBotToken { get; set; }
    public long TelegramChatId { get; set; }
    public int TrackId { get; set; } = 1417;
    public int KartId { get; set; } = 282;

    // RaceArt API:
    public string TrackSlug { get; set; }
    public string TrackConfiguration { get; set; }
    public int TrackConfigurationId { get; set; }
    public string KartType { get; set; }
    public int KartTypeId { get; set; }

    // Not in appsettings.json, set by arguments or environment variables
    public bool BotDisabled { get; set; }
    public bool RunOnce { get; set; }
    public int Pause { get; set; } = 60;

    // Max position to notify about (1-100)
    public int TelegramMaxPosition { get; set; } = 3; 

    public string SessionUrl { get; set; }

    public WatchRacersSettings WatchRacers { get; set; } = new();

    internal string GetSessionUrl(string username, string sessionId)
    {
        return SessionUrl == null ? null : string.Format(SessionUrl, username, sessionId);
    }
}

public class WatchRacersSettings
{
    public List<int> UserIds { get; set; } = [];
    public int MaxDays { get; set; }
}