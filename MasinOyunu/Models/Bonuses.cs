using MasinOyunu.Core;

namespace MasinOyunu.Models;

/// <summary>Sikkə: yığanda əlavə xal verir.</summary>
public class Coin : FallingObject
{
    public Coin(int lane) : base(lane, 36, 36)
    {
    }

    public override bool OnHit(GameEngine engine)
    {
        engine.CollectCoin();
        return true;
    }

    public override void Draw(Graphics g)
    {
        g.FillEllipse(Brushes.Goldenrod, Bounds);
        g.FillEllipse(Brushes.Gold, RectangleF.Inflate(Bounds, -4, -4));
        Shapes.FillRounded(g, Color.Goldenrod, X + Width / 2 - 3, Y + 10, 6, Height - 20, 2);
    }
}

/// <summary>Ürək: itirilmiş bir canı geri qaytarır.</summary>
public class Heart : FallingObject
{
    public Heart(int lane) : base(lane, 38, 36)
    {
    }

    public override bool OnHit(GameEngine engine)
    {
        engine.GainLife();
        return true;
    }

    public override void Draw(Graphics g)
    {
        // Ürək iki dairə və bir üçbucaqdan düzəldilir
        float half = Width / 2;
        g.FillEllipse(Brushes.DeepPink, X, Y, half + 2, half + 2);
        g.FillEllipse(Brushes.DeepPink, X + half - 2, Y, half + 2, half + 2);

        PointF[] bottom =
        {
            new PointF(X + 2, Y + half * 0.8f),
            new PointF(X + Width - 2, Y + half * 0.8f),
            new PointF(X + half, Y + Height)
        };
        g.FillPolygon(Brushes.DeepPink, bottom);
    }
}
