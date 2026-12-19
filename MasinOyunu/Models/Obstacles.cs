using MasinOyunu.Core;

namespace MasinOyunu.Models;

/// <summary>
/// Bütün maneələrin ortaq davranışı: dəyəndə can aparır, yanından keçəndə xal verir.
/// </summary>
public abstract class Obstacle : FallingObject
{
    protected Obstacle(int lane, float width, float height) : base(lane, width, height)
    {
    }

    public override bool OnHit(GameEngine engine) => engine.LoseLife();

    public override void OnPassed(GameEngine engine) => engine.ObstacleDodged();
}

/// <summary>Yolda xarab olub qalmış maşın (qəza işıqları yanıb-sönür).</summary>
public class BrokenCar : Obstacle
{
    private readonly Color color;

    public BrokenCar(int lane, Color color) : base(lane, 54, 92)
    {
        this.color = color;
    }

    public override void Draw(Graphics g)
    {
        Shapes.DrawCar(g, Bounds, color);

        // Saniyədə təxminən 2 dəfə yanıb-sönən qəza işıqları
        bool lightsOn = (int)(Age * 4) % 2 == 0;
        Color light = lightsOn ? Color.Orange : Color.SaddleBrown;
        Shapes.FillRounded(g, light, X + 5, Y + 3, 10, 6, 2);
        Shapes.FillRounded(g, light, X + Width - 15, Y + 3, 10, 6, 2);
        Shapes.FillRounded(g, light, X + 5, Y + Height - 9, 10, 6, 2);
        Shapes.FillRounded(g, light, X + Width - 15, Y + Height - 9, 10, 6, 2);
    }
}

/// <summary>Dayanmış yük maşını: ən böyük maneə.</summary>
public class Truck : Obstacle
{
    public const float TruckHeight = 130;

    public Truck(int lane) : base(lane, 64, TruckHeight)
    {
    }

    public override void Draw(Graphics g)
    {
        // Kabina
        Shapes.FillRounded(g, Color.SteelBlue, X + 6, Y, Width - 12, 36, 7);
        Shapes.FillRounded(g, Color.LightCyan, X + 12, Y + 8, Width - 24, 12, 3);

        // Yük yeri
        Shapes.FillRounded(g, Color.Gainsboro, X, Y + 34, Width, Height - 34, 4);
        using var pen = new Pen(Color.DarkGray, 2);
        for (float lineY = Y + 52; lineY < Y + Height - 10; lineY += 18)
            g.DrawLine(pen, X + 6, lineY, X + Width - 6, lineY);

        // Arxa işıqlar
        Shapes.FillRounded(g, Color.Red, X + 4, Y + Height - 8, 12, 5, 2);
        Shapes.FillRounded(g, Color.Red, X + Width - 16, Y + Height - 8, 12, 5, 2);
    }
}

/// <summary>Ağ-qırmızı zolaqlı yol baryeri: ən enli maneə.</summary>
public class RoadBarrier : Obstacle
{
    public RoadBarrier(int lane) : base(lane, 90, 32)
    {
    }

    public override void Draw(Graphics g)
    {
        Shapes.FillRounded(g, Color.DimGray, X + 10, Y + 4, 8, Height - 4, 2);
        Shapes.FillRounded(g, Color.DimGray, X + Width - 18, Y + 4, 8, Height - 4, 2);

        const int stripes = 6;
        float stripeWidth = Width / stripes;
        for (int i = 0; i < stripes; i++)
        {
            Brush brush = i % 2 == 0 ? Brushes.Crimson : Brushes.White;
            g.FillRectangle(brush, X + i * stripeWidth, Y + 2, stripeWidth, 18);
        }
    }
}

/// <summary>Yol konusu: ən kiçik maneə.</summary>
public class Cone : Obstacle
{
    public Cone(int lane) : base(lane, 42, 46)
    {
    }

    public override void Draw(Graphics g)
    {
        float center = X + Width / 2;
        Shapes.FillRounded(g, Color.OrangeRed, X, Y + Height - 9, Width, 9, 3);

        PointF[] body =
        {
            new PointF(center - 4, Y),
            new PointF(center + 4, Y),
            new PointF(center + 15, Y + Height - 8),
            new PointF(center - 15, Y + Height - 8)
        };
        g.FillPolygon(Brushes.DarkOrange, body);

        PointF[] stripe =
        {
            new PointF(center - 8, Y + 14),
            new PointF(center + 8, Y + 14),
            new PointF(center + 11, Y + 24),
            new PointF(center - 11, Y + 24)
        };
        g.FillPolygon(Brushes.White, stripe);
    }
}
