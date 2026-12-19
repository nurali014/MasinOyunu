using MasinOyunu.Core;
using MasinOyunu.Data;

namespace MasinOyunu.Forms;

/// <summary>Başlanğıc menyusu: ad, çətinlik və maşının rəngi seçilir.</summary>
public partial class MenuForm : Form
{
    // Rənglərin sırası cmbColor siyahısındakı sıra ilə eynidir
    private static readonly Color[] CarColors =
        { Color.Crimson, Color.RoyalBlue, Color.LimeGreen, Color.Gold };

    private readonly RecordStore recordStore = new RecordStore();

    public MenuForm()
    {
        InitializeComponent();
        cmbDifficulty.SelectedIndex = (int)Difficulty.Medium;
        cmbColor.SelectedIndex = 0;
    }

    private void btnStart_Click(object sender, EventArgs e)
    {
        string name = txtName.Text.Trim();
        if (name.Length == 0)
        {
            MessageBox.Show("Zəhmət olmasa, adınızı yazın.", "Ad boşdur",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtName.Focus();
            return;
        }

        var settings = new GameSettings
        {
            PlayerName = name,
            Difficulty = (Difficulty)cmbDifficulty.SelectedIndex,
            CarColor = CarColors[cmbColor.SelectedIndex]
        };

        // Oyun bağlanana qədər menyu gizlənir
        Hide();
        using (var gameForm = new GameForm(settings, recordStore))
            gameForm.ShowDialog();
        Show();
        Activate();
    }

    private void btnRecords_Click(object sender, EventArgs e)
    {
        using var recordsForm = new RecordsForm(recordStore);
        recordsForm.ShowDialog(this);
    }

    private void btnRules_Click(object sender, EventArgs e)
    {
        string rules =
            "Məqsəd: maneələrə dəymədən mümkün qədər çox xal toplamaq.\n\n" +
            "• Ox düymələri və ya W A S D: maşını idarə et\n" +
            "• P: pauza\n" +
            "• R: yenidən başla\n" +
            "• Esc: menyuya qayıt\n\n" +
            "• Keçilən hər maneə: +10 xal\n" +
            "• Sikkə: +50 xal\n" +
            "• Ürək: itirilmiş canı qaytarır\n\n" +
            "Cəmi 3 can var. Hər 12 maneədən sonra səviyyə və sürət artır.";
        MessageBox.Show(rules, "Qaydalar", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnExit_Click(object sender, EventArgs e)
    {
        Close();
    }
}
