using System.Text.Json;

namespace MasinOyunu.Data;

/// <summary>Bir oyunun nəticəsi.</summary>
public class GameRecord
{
    public string PlayerName { get; set; }
    public int Score { get; set; }
    public int Level { get; set; }
    public string Difficulty { get; set; }
    public DateTime Date { get; set; }
}

/// <summary>
/// Ən yaxşı 10 nəticəni JSON faylında saxlayır.
/// Fayl: %AppData%\MasinOyunu\rekordlar.json
/// </summary>
public class RecordStore
{
    public const int MaxRecords = 10;

    private readonly string filePath;

    public RecordStore() : this(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "MasinOyunu", "rekordlar.json"))
    {
    }

    public RecordStore(string filePath)
    {
        this.filePath = filePath;
    }

    /// <summary>Rekordları oxuyur. Fayl yoxdursa və ya zədələnibsə, boş siyahı qaytarır.</summary>
    public List<GameRecord> Load()
    {
        if (!File.Exists(filePath))
            return new List<GameRecord>();

        try
        {
            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<GameRecord>>(json) ?? new List<GameRecord>();
        }
        catch (Exception ex) when (ex is JsonException || ex is IOException)
        {
            return new List<GameRecord>();
        }
    }

    /// <summary>Ən yüksək xal (rekord yoxdursa 0).</summary>
    public int GetBestScore() => Load().Select(r => r.Score).DefaultIfEmpty(0).Max();

    /// <summary>Nəticəni əlavə edir və yalnız ən yaxşı 10-nu saxlayır.</summary>
    public void Add(GameRecord record)
    {
        List<GameRecord> records = Load();
        records.Add(record);

        List<GameRecord> best = records
            .OrderByDescending(r => r.Score)
            .Take(MaxRecords)
            .ToList();
        Save(best);
    }

    public void Clear() => Save(new List<GameRecord>());

    private void Save(List<GameRecord> records)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(filePath));
        var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(filePath, JsonSerializer.Serialize(records, options));
    }
}
