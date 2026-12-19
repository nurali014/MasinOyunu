using MasinOyunu.Data;

namespace MasinOyunu.Forms;

/// <summary>Ən yaxşı 10 nəticəni cədvəldə göstərir.</summary>
public partial class RecordsForm : Form
{
    private readonly RecordStore recordStore;

    public RecordsForm(RecordStore recordStore)
    {
        InitializeComponent();
        this.recordStore = recordStore;
        ShowRecords();
    }

    private void ShowRecords()
    {
        dgvRecords.Rows.Clear();

        int place = 1;
        foreach (GameRecord record in recordStore.Load())
        {
            dgvRecords.Rows.Add(place, record.PlayerName, record.Score, record.Level,
                record.Difficulty, record.Date.ToString("dd.MM.yyyy HH:mm"));
            place++;
        }

        dgvRecords.ClearSelection();
        btnClear.Enabled = dgvRecords.Rows.Count > 0;
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        DialogResult answer = MessageBox.Show("Bütün rekordlar silinsin?", "Təsdiq",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes)
            return;

        try
        {
            recordStore.Clear();
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            MessageBox.Show("Rekordlar silinmədi: " + ex.Message, "Xəta",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        ShowRecords();
    }

    private void btnClose_Click(object sender, EventArgs e)
    {
        Close();
    }
}
