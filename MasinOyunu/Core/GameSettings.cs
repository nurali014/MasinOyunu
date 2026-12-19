namespace MasinOyunu.Core;

/// <summary>Oyunun çətinlik dərəcəsi. Sıra menyudakı ComboBox ilə eynidir.</summary>
public enum Difficulty
{
    Easy,
    Medium,
    Hard
}

/// <summary>Oyunun hazırkı vəziyyəti.</summary>
public enum GameState
{
    Running,
    Paused,
    Over
}

/// <summary>Menyuda seçilən və oyun pəncərəsinə ötürülən parametrlər.</summary>
public class GameSettings
{
    public string PlayerName { get; set; } = "Oyunçu";
    public Difficulty Difficulty { get; set; } = Difficulty.Medium;
    public Color CarColor { get; set; } = Color.Crimson;

    /// <summary>Çətinliyin Azərbaycan dilində adı.</summary>
    public string DifficultyName => Difficulty switch
    {
        Difficulty.Easy => "Asan",
        Difficulty.Medium => "Orta",
        _ => "Çətin"
    };
}
