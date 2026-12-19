using System.Diagnostics;
using System.Drawing.Drawing2D;
using MasinOyunu.Core;
using MasinOyunu.Data;

namespace MasinOyunu.Forms;

/// <summary>
/// Oyun pəncərəsi. Klaviaturanı oxuyur, taymerlə GameEngine-i işlədir və nəticəni çəkir.
/// </summary>
public partial class GameForm : Form
{
    private readonly GameSettings settings;
    private readonly RecordStore recordStore;

    // Hazırda basılı saxlanılan düymələr (eyni anda iki düymə basmaq mümkün olsun deyə)
    private readonly HashSet<Keys> pressedKeys = new HashSet<Keys>();

    // İki kadr arasında keçən dəqiq vaxtı ölçür
    private readonly Stopwatch frameWatch = new Stopwatch();

    private GameEngine engine;
    private int bestScore;
    private bool isNewRecord;

    public GameForm(GameSettings settings, RecordStore recordStore)
    {
        InitializeComponent();
        this.settings = settings;
        this.recordStore = recordStore;

        lblPlayer.Text = settings.PlayerName;
        lblDifficulty.Text = "Çətinlik: " + settings.DifficultyName;
        StartNewGame();
    }

    private void StartNewGame()
    {
        engine = new GameEngine(settings.Difficulty, settings.CarColor);
        engine.GameOver += Engine_GameOver;

        bestScore = recordStore.GetBestScore();
        isNewRecord = false;
        pressedKeys.Clear();

        frameWatch.Restart();
        tmrGame.Start();
        RefreshScreen();
    }

    // ---- Oyun dövrü ----

    private void tmrGame_Tick(object sender, EventArgs e)
    {
        // Kompüter bir anlıq donsa, maşın "sıçramasın" deyə vaxtı 0.05 saniyə ilə məhdudlaşdırırıq
        float dt = (float)Math.Min(frameWatch.Elapsed.TotalSeconds, 0.05);
        frameWatch.Restart();

        int directionX = 0;
        int directionY = 0;
        if (IsPressed(Keys.Left, Keys.A)) directionX--;
        if (IsPressed(Keys.Right, Keys.D)) directionX++;
        if (IsPressed(Keys.Up, Keys.W)) directionY--;
        if (IsPressed(Keys.Down, Keys.S)) directionY++;

        engine.Update(dt, directionX, directionY);
        RefreshScreen();
    }

    private bool IsPressed(Keys first, Keys second) =>
        pressedKeys.Contains(first) || pressedKeys.Contains(second);

    private void Engine_GameOver(object sender, EventArgs e)
    {
        tmrGame.Stop();
        if (engine.Score == 0)
            return;

        isNewRecord = engine.Score > bestScore;
        try
        {
            recordStore.Add(new GameRecord
            {
                PlayerName = settings.PlayerName,
                Score = engine.Score,
                Level = engine.Level,
                Difficulty = settings.DifficultyName,
                Date = DateTime.Now
            });
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            MessageBox.Show("Rekord yadda saxlanmadı: " + ex.Message, "Xəta",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void TogglePause()
    {
        engine.TogglePause();
        pressedKeys.Clear();
        RefreshScreen();
    }

    // ---- Ekran ----

    /// <summary>Yan paneldəki yazıları yeniləyir və oyun sahəsini yenidən çəkdirir.</summary>
    private void RefreshScreen()
    {
        lblScore.Text = engine.Score.ToString();
        lblBest.Text = "Rekord: " + Math.Max(bestScore, engine.Score);
        lblLives.Text = new string('♥', engine.Lives) + new string('♡', GameEngine.MaxLives - engine.Lives);
        lblLevel.Text = "Səviyyə: " + engine.Level;
        lblSpeed.Text = $"Sürət: {engine.RoadSpeed / 3:0} km/saat";
        lblCoins.Text = "Sikkə: " + engine.Coins;

        btnPause.Text = engine.State == GameState.Paused ? "Davam et (P)" : "Pauza (P)";
        btnPause.Enabled = engine.State != GameState.Over;

        pbGame.Invalidate(); // pbGame_Paint metodunu çağırtdırır
    }

    private void pbGame_Paint(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Oyun sahəsi həmişə 480x640-dır, ekrandakı real ölçüyə burada uyğunlaşdırılır
        g.ScaleTransform(
            (float)pbGame.ClientSize.Width / GameEngine.WorldWidth,
            (float)pbGame.ClientSize.Height / GameEngine.WorldHeight);

        engine.Draw(g);

        if (engine.State == GameState.Paused)
            DrawMessage(g, "PAUZA", "Davam etmək üçün P düyməsini bas");
        else if (engine.State == GameState.Over)
            DrawMessage(g, "OYUN BİTDİ",
                (isNewRecord ? "YENİ REKORD! " : "") + $"Xal: {engine.Score}\nR: yenidən     Esc: menyu");
    }

    private static void DrawMessage(Graphics g, string title, string text)
    {
        using var shade = new SolidBrush(Color.FromArgb(170, 0, 0, 0));
        g.FillRectangle(shade, 0, 0, GameEngine.WorldWidth, GameEngine.WorldHeight);

        // Ölçü piksellə verilir ki, yazı da oyun sahəsi ilə birlikdə miqyaslansın
        using var titleFont = new Font("Segoe UI", 50, FontStyle.Bold, GraphicsUnit.Pixel);
        using var textFont = new Font("Segoe UI", 21, FontStyle.Regular, GraphicsUnit.Pixel);
        using var center = new StringFormat { Alignment = StringAlignment.Center };

        g.DrawString(title, titleFont, Brushes.Gold,
            new RectangleF(0, 220, GameEngine.WorldWidth, 70), center);
        g.DrawString(text, textFont, Brushes.White,
            new RectangleF(0, 300, GameEngine.WorldWidth, 90), center);
    }

    // ---- Klaviatura ----

    private void GameForm_KeyDown(object sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.P:
                TogglePause();
                break;
            case Keys.R:
                StartNewGame();
                break;
            case Keys.Escape:
                Close();
                break;
            default:
                pressedKeys.Add(e.KeyCode);
                break;
        }
    }

    private void GameForm_KeyUp(object sender, KeyEventArgs e)
    {
        pressedKeys.Remove(e.KeyCode);
    }

    /// <summary>
    /// Windows Forms ox düymələrini adətən fokusu düymələr arasında gəzdirmək üçün istifadə edir.
    /// false qaytarmaqla onları KeyDown hadisəsinə ötürürük.
    /// </summary>
    protected override bool ProcessDialogKey(Keys keyData)
    {
        switch (keyData & Keys.KeyCode)
        {
            case Keys.Left:
            case Keys.Right:
            case Keys.Up:
            case Keys.Down:
                return false;
            default:
                return base.ProcessDialogKey(keyData);
        }
    }

    /// <summary>İstifadəçi başqa pəncərəyə keçəndə oyun avtomatik pauzaya düşür.</summary>
    private void GameForm_Deactivate(object sender, EventArgs e)
    {
        if (engine.State == GameState.Running)
            TogglePause();
    }

    // ---- Düymələr ----

    private void btnPause_Click(object sender, EventArgs e)
    {
        TogglePause();
        ActiveControl = null; // fokus düymədə qalmasın, klaviatura oyuna işləsin
    }

    private void btnRestart_Click(object sender, EventArgs e)
    {
        StartNewGame();
        ActiveControl = null;
    }

    private void btnMenu_Click(object sender, EventArgs e)
    {
        Close();
    }
}
