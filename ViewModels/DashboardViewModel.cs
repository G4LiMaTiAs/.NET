namespace Filmdle.ViewModels;

public class MinigameTileViewModel
{
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string IconHtml { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string BadgeText { get; set; } = "Dostępne dzisiaj";
    public bool CompletedToday { get; set; }
    public string AccentClass { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}

public class DashboardViewModel
{
    public string WelcomeName { get; set; } = "Wędrowcze";
    public DateTime ChallengeDate { get; set; } = DateTime.Now;
    public int SeededMoviesCount { get; set; }
    public int SeededActorsCount { get; set; }
    public int SeededQuotesCount { get; set; }
    public string DailyStatusText { get; set; } = "0 / 3 Ukończone dzisiaj";
    public List<MinigameTileViewModel> Minigames { get; set; } = new();
    public string TodayKey { get; set; } = string.Empty;
    public string YesterdayKey { get; set; } = string.Empty;
}