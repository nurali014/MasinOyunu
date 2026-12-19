namespace MasinOyunu.Forms
{
    partial class RecordsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvRecords = new DataGridView();
            colPlace = new DataGridViewTextBoxColumn();
            colPlayer = new DataGridViewTextBoxColumn();
            colScore = new DataGridViewTextBoxColumn();
            colLevel = new DataGridViewTextBoxColumn();
            colDifficulty = new DataGridViewTextBoxColumn();
            colDate = new DataGridViewTextBoxColumn();
            btnClear = new Button();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRecords).BeginInit();
            SuspendLayout();
            //
            // dgvRecords
            //
            dgvRecords.AllowUserToAddRows = false;
            dgvRecords.AllowUserToDeleteRows = false;
            dgvRecords.AllowUserToResizeRows = false;
            dgvRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecords.BackgroundColor = Color.White;
            dgvRecords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecords.Columns.AddRange(new DataGridViewColumn[] { colPlace, colPlayer, colScore, colLevel, colDifficulty, colDate });
            dgvRecords.Location = new Point(12, 12);
            dgvRecords.Name = "dgvRecords";
            dgvRecords.ReadOnly = true;
            dgvRecords.RowHeadersVisible = false;
            dgvRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecords.Size = new Size(576, 290);
            dgvRecords.TabIndex = 0;
            //
            // colPlace
            //
            colPlace.FillWeight = 35F;
            colPlace.HeaderText = "Yer";
            colPlace.Name = "colPlace";
            colPlace.ReadOnly = true;
            //
            // colPlayer
            //
            colPlayer.FillWeight = 120F;
            colPlayer.HeaderText = "Oyunçu";
            colPlayer.Name = "colPlayer";
            colPlayer.ReadOnly = true;
            //
            // colScore
            //
            colScore.FillWeight = 60F;
            colScore.HeaderText = "Xal";
            colScore.Name = "colScore";
            colScore.ReadOnly = true;
            //
            // colLevel
            //
            colLevel.FillWeight = 65F;
            colLevel.HeaderText = "Səviyyə";
            colLevel.Name = "colLevel";
            colLevel.ReadOnly = true;
            //
            // colDifficulty
            //
            colDifficulty.FillWeight = 65F;
            colDifficulty.HeaderText = "Çətinlik";
            colDifficulty.Name = "colDifficulty";
            colDifficulty.ReadOnly = true;
            //
            // colDate
            //
            colDate.FillWeight = 115F;
            colDate.HeaderText = "Tarix";
            colDate.Name = "colDate";
            colDate.ReadOnly = true;
            //
            // btnClear
            //
            btnClear.Location = new Point(12, 314);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(130, 34);
            btnClear.TabIndex = 1;
            btnClear.Text = "Təmizlə";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            //
            // btnClose
            //
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(458, 314);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(130, 34);
            btnClose.TabIndex = 2;
            btnClose.Text = "Bağla";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            //
            // RecordsForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(600, 360);
            Controls.Add(btnClose);
            Controls.Add(btnClear);
            Controls.Add(dgvRecords);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RecordsForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Rekordlar: ən yaxşı 10 nəticə";
            ((System.ComponentModel.ISupportInitialize)dgvRecords).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvRecords;
        private DataGridViewTextBoxColumn colPlace;
        private DataGridViewTextBoxColumn colPlayer;
        private DataGridViewTextBoxColumn colScore;
        private DataGridViewTextBoxColumn colLevel;
        private DataGridViewTextBoxColumn colDifficulty;
        private DataGridViewTextBoxColumn colDate;
        private Button btnClear;
        private Button btnClose;
    }
}
