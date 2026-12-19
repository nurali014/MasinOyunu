using MasinOyunu.Core;

namespace MasinOyunu.Models;

/// <summary>Oyunçunun idarə etdiyi maşın.</summary>
public class PlayerCar : GameObject
{
    public const float CarWidth = 50;
    public const float CarHeight = 90;

    private const float HorizontalSpeed = 460; // piksel/saniyə
    private const float VerticalSpeed = 300;
    private const float ProtectionSeconds = 1.5f;

    private readonly Color color;
    private float protectionLeft;

    public PlayerCar(Color color)
        : base((GameEngine.WorldWidth - CarWidth) / 2,
               GameEngine.WorldHeight - CarHeight - 20,
               CarWidth, CarHeight)
    {
        this.color = color;
    }

    /// <summary>Zərbədən sonra maşın qısa müddət qorunur və yenidən can itirmir.</summary>
    public bool IsProtected => protectionLeft > 0;

    /// <summary>
    /// Maşını hərəkət etdirir. directionX və directionY: -1, 0 və ya 1.
    /// </summary>
    public void Move(float dt, int directionX, int directionY)
    {
        protectionLeft = Math.Max(0, protectionLeft - dt);

        float newX = X + directionX * HorizontalSpeed * dt;
        float newY = Y + directionY * VerticalSpeed * dt;

        // Math.Clamp maşını yolun sərhədləri daxilində saxlayır
        X = Math.Clamp(newX, Road.Left + 4, Road.Right - Width - 4);
        Y = Math.Clamp(newY, GameEngine.WorldHeight * 0.4f, GameEngine.WorldHeight - Height - 10);
    }

    public void StartProtection() => protectionLeft = ProtectionSeconds;

    public override void Draw(Graphics g)
    {
        // Qorunma müddətində maşın yanıb-sönür
        if (IsProtected && (int)(protectionLeft * 10) % 2 == 0)
            return;

        Shapes.DrawCar(g, Bounds, color);

        // Ön (sarı) və arxa (qırmızı) işıqlar
        Shapes.FillRounded(g, Color.LightYellow, X + 5, Y + 2, 11, 6, 2);
        Shapes.FillRounded(g, Color.LightYellow, X + Width - 16, Y + 2, 11, 6, 2);
        Shapes.FillRounded(g, Color.Red, X + 5, Y + Height - 7, 11, 5, 2);
        Shapes.FillRounded(g, Color.Red, X + Width - 16, Y + Height - 7, 11, 5, 2);
    }
}
