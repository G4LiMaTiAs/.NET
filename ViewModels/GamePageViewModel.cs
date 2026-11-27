namespace Filmdle.ViewModels;

public class GamePageViewModel
{
    public string GameType { get; set; } = "";
    public string Title { get; set; } = "";
    public string Icon { get; set; } = "";
    public string Day { get; set; } = "today";   // "today" / "yesterday"
    public string DateKey { get; set; } = "";    // "yyyy-MM-dd" – klucz w localStorage
    public int MaxAttempts { get; set; }
    public bool IsAuthenticated { get; set; }
    public bool Completed { get; set; }          // wynik już zapisany na koncie
}

// Body POST /api/results
public record ResultRequest(string GameType, string? Day, bool Won, int Attempts);
