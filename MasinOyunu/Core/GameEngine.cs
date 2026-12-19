using MasinOyunu.Models;

namespace MasinOyunu.Core;

/// <summary>
/// Oyunun bütün məntiqi: hərəkət, maneələrin yaranması, toqquşma, xal və səviyyə.
/// Bu sinif formadan asılı deyil; forma yalnız düymələri ötürür və nəticəni göstərir.
/// </summary>
public class GameEngine
{
    // Oyun sahəsinin ölçüsü. Ekran ölçüsü fərqli olsa, forma şəkli miqyaslayır
    public const int WorldWidth = 480;
    public const int WorldHeight = 640;

    public const int MaxLives = 3;
    public const int MaxLevel = 10;

    private const int DodgePoints = 10;
    private const int CoinPoints = 50;
    private const int DodgesPerLevel = 12;
    private const int SpeedPerLevel = 35;

    private static readonly Color[] BrokenCarColors =
        { Color.MediumPurple, Color.Teal, Color.SandyBrown, Color.SlateGray };

    private readonly Random random;
    private readonly Difficulty difficulty;
    private readonly Road road = new Road();
    private readonly List<FallingObject> objects = new List<FallingObject>();
    private float distanceToNextWave = 150;

    public PlayerCar Player { get; }
    public GameState State { get; private set; } = GameState.Running;
    public int Score { get; private set; }
    public int Coins { get; private set; }
    public int Dodged { get; private set; }
    public int Lives { get; private set; } = MaxLives;

    public IReadOnlyList<FallingObject> Objects => objects;

    /// <summary>Canlar bitəndə baş verən hadisə. Forma ona abunə olur.</summary>
    public event EventHandler GameOver;

    public GameEngine(Difficulty difficulty, Color carColor, Random random = null)
    {
        this.difficulty = difficulty;
        this.random = random ?? new Random();
        Player = new PlayerCar(carColor);
    }

    /// <summary>Hər 12 keçilən maneədən sonra səviyyə 1 vahid artır.</summary>
    public int Level => Math.Min(MaxLevel, 1 + Dodged / DodgesPerLevel);

    /// <summary>Yolun sürəti (piksel/saniyə): çətinlikdən və səviyyədən asılıdır.</summary>
    public float RoadSpeed
    {
        get
        {
            int baseSpeed = difficulty switch
            {
                Difficulty.Easy => 220,
                Difficulty.Medium => 280,
                _ => 340
            };
            return baseSpeed + (Level - 1) * SpeedPerLevel;
        }
    }

    /// <summary>
    /// Oyunun bir addımı. Taymer onu saniyədə təxminən 60 dəfə çağırır.
    /// dt - əvvəlki addımdan keçən vaxt (saniyə). Ona görə sürət kompüterin gücündən asılı deyil.
    /// </summary>
    public void Update(float dt, int directionX, int directionY)
    {
        if (State != GameState.Running)
            return;

        float step = RoadSpeed * dt;

        Player.Move(dt, directionX, directionY);
        road.Move(step);

        distanceToNextWave -= step;
        if (distanceToNextWave <= 0)
        {
            SpawnWave();
            distanceToNextWave += GetWaveGap();
        }

        UpdateObjects(step, dt);
    }

    /// <summary>Obyektləri hərəkət etdirir, toqquşmanı yoxlayır və ekrandan çıxanları silir.</summary>
    private void UpdateObjects(float step, float dt)
    {
        // Siyahıdan element sildiyimiz üçün sondan əvvələ gedirik
        for (int i = objects.Count - 1; i >= 0; i--)
        {
            FallingObject obj = objects[i];
            obj.Move(step, dt);

            if (obj.CollidesWith(Player))
            {
                if (obj.OnHit(this))
                    objects.RemoveAt(i);

                if (State == GameState.Over)
                    return;
            }
            else if (obj.Y > WorldHeight)
            {
                obj.OnPassed(this);
                objects.RemoveAt(i);
            }
        }
    }

    /// <summary>
    /// Yeni maneə sırası yaradır. 4 zolaqdan ən çoxu 3-ü tutulur,
    /// yəni keçmək üçün həmişə ən azı bir boş zolaq qalır.
    /// </summary>
    private void SpawnWave()
    {
        // Zolaqların nömrələrini təsadüfi qarışdırırıq
        List<int> lanes = Enumerable.Range(0, Road.LaneCount).OrderBy(_ => random.Next()).ToList();

        int maxObstacles = difficulty != Difficulty.Easy && Level >= 4 ? 3 : 2;
        int obstacleCount = random.Next(1, maxObstacles + 1);

        for (int i = 0; i < obstacleCount; i++)
            objects.Add(CreateObstacle(lanes[i]));

        // Boş qalan zolaqlardan birində bonus ola bilər
        int freeLane = lanes[obstacleCount];
        double chance = random.NextDouble();
        if (Lives < MaxLives && chance < 0.10)
            objects.Add(new Heart(freeLane));
        else if (chance < 0.50)
            objects.Add(new Coin(freeLane));
    }

    private Obstacle CreateObstacle(int lane)
    {
        return random.Next(4) switch
        {
            0 => new BrokenCar(lane, BrokenCarColors[random.Next(BrokenCarColors.Length)]),
            1 => new Truck(lane),
            2 => new RoadBarrier(lane),
            _ => new Cone(lane)
        };
    }

    /// <summary>
    /// İki maneə sırası arasındakı məsafə. Sürət artdıqca məsafə də artır ki,
    /// oyunçunun boş zolağa keçməyə həmişə vaxtı çatsın.
    /// </summary>
    private float GetWaveGap()
    {
        float reactionSeconds = 1.25f - Level * 0.04f;
        return RoadSpeed * reactionSeconds + Truck.TruckHeight + PlayerCar.CarHeight;
    }

    // ---- Obyektlərin çağırdığı metodlar ----

    /// <summary>Bir can aparır. Maşın qorunursa heç nə etmir və false qaytarır.</summary>
    public bool LoseLife()
    {
        if (Player.IsProtected)
            return false;

        Lives--;
        Player.StartProtection();

        if (Lives == 0)
        {
            State = GameState.Over;
            GameOver?.Invoke(this, EventArgs.Empty);
        }
        return true;
    }

    public void GainLife() => Lives = Math.Min(MaxLives, Lives + 1);

    public void CollectCoin()
    {
        Coins++;
        Score += CoinPoints;
    }

    public void ObstacleDodged()
    {
        Dodged++;
        Score += DodgePoints;
    }

    /// <summary>Pauzaya salır və ya davam etdirir.</summary>
    public void TogglePause()
    {
        if (State == GameState.Running)
            State = GameState.Paused;
        else if (State == GameState.Paused)
            State = GameState.Running;
    }

    public void Draw(Graphics g)
    {
        road.Draw(g);
        foreach (FallingObject obj in objects)
            obj.Draw(g);
        Player.Draw(g);
    }
}
