namespace MasinOyunu.Models;

/// <summary>
/// Oyundakı bütün obyektlərin ana (abstrakt) sinfi.
/// Mövqe, ölçü və toqquşma yoxlaması burada bir dəfə yazılır, qalan siniflər onu miras alır.
/// </summary>
public abstract class GameObject
{
    // Obyektin kənarlarından bu qədər piksel toqquşmada nəzərə alınmır (oyun daha ədalətli olur)
    private const float HitMargin = 5;

    public float X { get; protected set; }
    public float Y { get; protected set; }
    public float Width { get; }
    public float Height { get; }

    protected GameObject(float x, float y, float width, float height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    /// <summary>Obyektin ekranda tutduğu düzbucaqlı.</summary>
    public RectangleF Bounds => new RectangleF(X, Y, Width, Height);

    /// <summary>Toqquşma üçün istifadə olunan, bir az kiçildilmiş düzbucaqlı.</summary>
    public RectangleF HitBox => RectangleF.Inflate(Bounds, -HitMargin, -HitMargin);

    public bool CollidesWith(GameObject other) => HitBox.IntersectsWith(other.HitBox);

    /// <summary>Hər obyekt özünü necə çəkəcəyini özü bilir (polimorfizm).</summary>
    public abstract void Draw(Graphics g);
}
