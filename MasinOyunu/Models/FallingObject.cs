using MasinOyunu.Core;

namespace MasinOyunu.Models;

/// <summary>
/// Yolla birlikdə yuxarıdan aşağı hərəkət edən obyekt: maneə və ya bonus.
/// </summary>
public abstract class FallingObject : GameObject
{
    /// <summary>Obyektin yaranmasından keçən vaxt (saniyə). Yanıb-sönən işıqlar üçün lazımdır.</summary>
    protected float Age { get; private set; }

    /// <summary>Obyektin yerləşdiyi zolaq (0-dan başlayır).</summary>
    public int Lane { get; }

    // Obyekt seçilən zolağın ortasında, ekranın yuxarı kənarından bir az kənarda yaranır
    protected FallingObject(int lane, float width, float height)
        : base(Road.LaneCenter(lane) - width / 2, -height, width, height)
    {
        Lane = lane;
    }

    public void Move(float step, float dt)
    {
        Y += step;
        Age += dt;
    }

    /// <summary>
    /// Oyunçunun maşını bu obyektə dəyəndə çağırılır.
    /// true qaytarsa, obyekt yoldan silinir.
    /// </summary>
    public abstract bool OnHit(GameEngine engine);

    /// <summary>Obyekt ekranın aşağısından çıxanda çağırılır.</summary>
    public virtual void OnPassed(GameEngine engine)
    {
    }
}
