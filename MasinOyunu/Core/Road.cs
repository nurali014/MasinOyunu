namespace MasinOyunu.Core;

/// <summary>
/// Yol: zolaqların ölçüləri və hərəkət edən yol xətləri.
/// </summary>
public class Road
{
    public const int LaneCount = 4;
    public const int LaneWidth = 105;
    public const int Left = 30;
    public const int Right = Left + LaneCount * LaneWidth;

    // Yol şəkli hər 160 pikseldən bir təkrarlanır
    private const int PatternLength = 160;

    private float offset;

    /// <summary>Verilmiş zolağın orta nöqtəsinin X koordinatı.</summary>
    public static float LaneCenter(int lane) => Left + lane * LaneWidth + LaneWidth / 2f;

    public void Move(float step)
    {
        // Qalıq (%) sayəsində offset həmişə 0 ilə 160 arasında qalır və yol sonsuz görünür
        offset = (offset + step) % PatternLength;
    }

    public void Draw(Graphics g)
    {
        // Ot və asfalt
        g.Clear(Color.ForestGreen);
        using var asphalt = new SolidBrush(Color.FromArgb(58, 60, 66));
        g.FillRectangle(asphalt, Left, 0, Right - Left, GameEngine.WorldHeight);

        // Yolun kənar xətləri
        g.FillRectangle(Brushes.White, Left, 0, 4, GameEngine.WorldHeight);
        g.FillRectangle(Brushes.White, Right - 4, 0, 4, GameEngine.WorldHeight);

        for (float y = offset - PatternLength; y < GameEngine.WorldHeight; y += PatternLength)
        {
            // Kənardakı kollar
            g.FillEllipse(Brushes.DarkGreen, 3, y + 20, 22, 22);
            g.FillEllipse(Brushes.DarkGreen, Right + 5, y + 95, 22, 22);

            // Zolaqlar arasındakı qırıq xətlər (hər təkrarda 2 ədəd)
            for (int lane = 1; lane < LaneCount; lane++)
            {
                float x = Left + lane * LaneWidth - 2;
                g.FillRectangle(Brushes.WhiteSmoke, x, y, 4, 42);
                g.FillRectangle(Brushes.WhiteSmoke, x, y + PatternLength / 2, 4, 42);
            }
        }
    }
}
