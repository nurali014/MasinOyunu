using System.Drawing.Drawing2D;

namespace MasinOyunu.Core;

/// <summary>
/// Bir neçə sinfin istifadə etdiyi köməkçi çəkim metodları (GDI+).
/// Oyunda hazır şəkil faylı yoxdur, hər şey kodla çəkilir.
/// </summary>
public static class Shapes
{
    /// <summary>Küncləri yumru düzbucaqlı çəkir.</summary>
    public static void FillRounded(Graphics g, Color color, float x, float y, float width, float height, float radius)
    {
        float d = radius * 2;
        using var path = new GraphicsPath();
        path.AddArc(x, y, d, d, 180, 90);
        path.AddArc(x + width - d, y, d, d, 270, 90);
        path.AddArc(x + width - d, y + height - d, d, d, 0, 90);
        path.AddArc(x, y + height - d, d, d, 90, 90);
        path.CloseFigure();

        using var brush = new SolidBrush(color);
        g.FillPath(brush, path);
    }

    /// <summary>Yuxarıdan görünən minik maşını çəkir (oyunçu və xarab maşın üçün ortaqdır).</summary>
    public static void DrawCar(Graphics g, RectangleF r, Color color)
    {
        // Təkərlər
        FillRounded(g, Color.Black, r.X - 3, r.Y + 14, 8, 18, 3);
        FillRounded(g, Color.Black, r.Right - 5, r.Y + 14, 8, 18, 3);
        FillRounded(g, Color.Black, r.X - 3, r.Bottom - 32, 8, 18, 3);
        FillRounded(g, Color.Black, r.Right - 5, r.Bottom - 32, 8, 18, 3);

        // Kuzov
        FillRounded(g, color, r.X, r.Y, r.Width, r.Height, 11);

        // Şüşələr və dam
        FillRounded(g, Color.LightSkyBlue, r.X + 7, r.Y + 22, r.Width - 14, 46, 6);
        FillRounded(g, ControlPaint.Dark(color, 0.05f), r.X + 8, r.Y + 35, r.Width - 16, 24, 4);
    }
}
