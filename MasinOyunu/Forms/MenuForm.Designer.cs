namespace MasinOyunu.Forms
{
    partial class MenuForm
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
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblName = new Label();
            txtName = new TextBox();
            lblDifficulty = new Label();
            cmbDifficulty = new ComboBox();
            lblColor = new Label();
            cmbColor = new ComboBox();
            btnStart = new Button();
            btnRecords = new Button();
            btnRules = new Button();
            btnExit = new Button();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Gold;
            lblTitle.Location = new Point(12, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(396, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "MAŞIN OYUNU";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblSubtitle
            //
            lblSubtitle.Font = new Font("Segoe UI", 11F);
            lblSubtitle.ForeColor = Color.Gainsboro;
            lblSubtitle.Location = new Point(12, 74);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(396, 26);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Manelərdən qaç, sikkələri topla!";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblName
            //
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 10F);
            lblName.Location = new Point(60, 124);
            lblName.Name = "lblName";
            lblName.Size = new Size(80, 19);
            lblName.TabIndex = 2;
            lblName.Text = "Oyunçunun adı";
            //
            // txtName
            //
            txtName.Font = new Font("Segoe UI", 11F);
            txtName.Location = new Point(60, 146);
            txtName.MaxLength = 20;
            txtName.Name = "txtName";
            txtName.Size = new Size(300, 27);
            txtName.TabIndex = 3;
            txtName.Text = "Nurəli";
            //
            // lblDifficulty
            //
            lblDifficulty.AutoSize = true;
            lblDifficulty.Font = new Font("Segoe UI", 10F);
            lblDifficulty.Location = new Point(60, 186);
            lblDifficulty.Name = "lblDifficulty";
            lblDifficulty.Size = new Size(54, 19);
            lblDifficulty.TabIndex = 4;
            lblDifficulty.Text = "Çətinlik";
            //
            // cmbDifficulty
            //
            cmbDifficulty.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDifficulty.Font = new Font("Segoe UI", 11F);
            cmbDifficulty.FormattingEnabled = true;
            cmbDifficulty.Items.AddRange(new object[] { "Asan", "Orta", "Çətin" });
            cmbDifficulty.Location = new Point(60, 208);
            cmbDifficulty.Name = "cmbDifficulty";
            cmbDifficulty.Size = new Size(140, 28);
            cmbDifficulty.TabIndex = 5;
            //
            // lblColor
            //
            lblColor.AutoSize = true;
            lblColor.Font = new Font("Segoe UI", 10F);
            lblColor.Location = new Point(220, 186);
            lblColor.Name = "lblColor";
            lblColor.Size = new Size(95, 19);
            lblColor.TabIndex = 6;
            lblColor.Text = "Maşının rəngi";
            //
            // cmbColor
            //
            cmbColor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbColor.Font = new Font("Segoe UI", 11F);
            cmbColor.FormattingEnabled = true;
            cmbColor.Items.AddRange(new object[] { "Qırmızı", "Göy", "Yaşıl", "Sarı" });
            cmbColor.Location = new Point(220, 208);
            cmbColor.Name = "cmbColor";
            cmbColor.Size = new Size(140, 28);
            cmbColor.TabIndex = 7;
            //
            // btnStart
            //
            btnStart.BackColor = Color.SeaGreen;
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnStart.Location = new Point(60, 264);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(300, 52);
            btnStart.TabIndex = 8;
            btnStart.Text = "Oyuna başla";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            //
            // btnRecords
            //
            btnRecords.BackColor = Color.SteelBlue;
            btnRecords.FlatAppearance.BorderSize = 0;
            btnRecords.FlatStyle = FlatStyle.Flat;
            btnRecords.Font = new Font("Segoe UI", 11F);
            btnRecords.Location = new Point(60, 328);
            btnRecords.Name = "btnRecords";
            btnRecords.Size = new Size(300, 40);
            btnRecords.TabIndex = 9;
            btnRecords.Text = "Rekordlar";
            btnRecords.UseVisualStyleBackColor = false;
            btnRecords.Click += btnRecords_Click;
            //
            // btnRules
            //
            btnRules.BackColor = Color.SteelBlue;
            btnRules.FlatAppearance.BorderSize = 0;
            btnRules.FlatStyle = FlatStyle.Flat;
            btnRules.Font = new Font("Segoe UI", 11F);
            btnRules.Location = new Point(60, 380);
            btnRules.Name = "btnRules";
            btnRules.Size = new Size(300, 40);
            btnRules.TabIndex = 10;
            btnRules.Text = "Qaydalar";
            btnRules.UseVisualStyleBackColor = false;
            btnRules.Click += btnRules_Click;
            //
            // btnExit
            //
            btnExit.BackColor = Color.DimGray;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 11F);
            btnExit.Location = new Point(60, 432);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(300, 40);
            btnExit.TabIndex = 11;
            btnExit.Text = "Çıxış";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            //
            // MenuForm
            //
            AcceptButton = btnStart;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(33, 37, 41);
            ClientSize = new Size(420, 500);
            Controls.Add(btnExit);
            Controls.Add(btnRules);
            Controls.Add(btnRecords);
            Controls.Add(btnStart);
            Controls.Add(cmbColor);
            Controls.Add(lblColor);
            Controls.Add(cmbDifficulty);
            Controls.Add(lblDifficulty);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MenuForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Manelərdən qaçan maşın oyunu";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblName;
        private TextBox txtName;
        private Label lblDifficulty;
        private ComboBox cmbDifficulty;
        private Label lblColor;
        private ComboBox cmbColor;
        private Button btnStart;
        private Button btnRecords;
        private Button btnRules;
        private Button btnExit;
    }
}
