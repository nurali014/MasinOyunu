using MasinOyunu.Forms;

namespace MasinOyunu;

internal static class Program
{
    /// <summary>Proqramın başlanğıc nöqtəsi: əvvəlcə menyu açılır.</summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MenuForm());
    }
}
