namespace MasinOyunu.Forms
{
    partial class GameForm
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
            components = new System.ComponentModel.Container();
            pbGame = new PictureBox();
            pnlInfo = new Panel();
            btnMenu = new Button();
            btnRestart = new Button();
            btnPause = new Button();
            lblHelp = new Label();
            lblCoins = new Label();
            lblSpeed = new Label();
            lblLevel = new Label();
            lblLives = new Label();
            lblBest = new Label();
            lblScore = new Label();
            lblScoreTitle = new Label();
            lblDifficulty = new Label();
            lblPlayer = new Label();
            tmrGame = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pbGame).BeginInit();
            pnlInfo.SuspendLayout();
            SuspendLayout();
            //
            // pbGame
            //
            pbGame.Dock = DockStyle.Fill;
            pbGame.Location = new Point(0, 0);
            pbGame.Name = "pbGame";
            pbGame.Size = new Size(480, 640);
            pbGame.TabIndex = 0;
            pbGame.TabStop = false;
            pbGame.Paint += pbGame_Paint;
            //
            // pnlInfo
            //
            pnlInfo.BackColor = Color.FromArgb(33, 37, 41);
            pnlInfo.Controls.Add(btnMenu);
            pnlInfo.Controls.Add(btnRestart);
            pnlInfo.Controls.Add(btnPause);
            pnlInfo.Controls.Add(lblHelp);
            pnlInfo.Controls.Add(lblCoins);
            pnlInfo.Controls.Add(lblSpeed);
            pnlInfo.Controls.Add(lblLevel);
            pnlInfo.Controls.Add(lblLives);
            pnlInfo.Controls.Add(lblBest);
            pnlInfo.Controls.Add(lblScore);
            pnlInfo.Controls.Add(lblScoreTitle);
            pnlInfo.Controls.Add(lblDifficulty);
            pnlInfo.Controls.Add(lblPlayer);
            pnlInfo.Dock = DockStyle.Right;
            pnlInfo.ForeColor = Color.White;
            pnlInfo.Location = new Point(480, 0);
            pnlInfo.Name = "pnlInfo";
            pnlInfo.Size = new Size(220, 640);
            pnlInfo.TabIndex = 1;
            //
            // btnMenu
            //
            btnMenu.BackColor = Color.DimGray;
            btnMenu.FlatAppearance.BorderSize = 0;
            btnMenu.FlatStyle = FlatStyle.Flat;
            btnMenu.Font = new Font("Segoe UI", 10F);
            btnMenu.Location = new Point(18, 584);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(184, 38);
            btnMenu.TabIndex = 12;
            btnMenu.TabStop = false;
            btnMenu.Text = "Menyu (Esc)";
            btnMenu.UseVisualStyleBackColor = false;
            btnMenu.Click += btnMenu_Click;
            //
            // btnRestart
            //
            btnRestart.BackColor = Color.SeaGreen;
            btnRestart.FlatAppearance.BorderSize = 0;
            btnRestart.FlatStyle = FlatStyle.Flat;
            btnRestart.Font = new Font("Segoe UI", 10F);
            btnRestart.Location = new Point(18, 538);
            btnRestart.Name = "btnRestart";
            btnRestart.Size = new Size(184, 38);
            btnRestart.TabIndex = 11;
            btnRestart.TabStop = false;
            btnRestart.Text = "Yenidən (R)";
            btnRestart.UseVisualStyleBackColor = false;
            btnRestart.Click += btnRestart_Click;
            //
            // btnPause
            //
            btnPause.BackColor = Color.SteelBlue;
            btnPause.FlatAppearance.BorderSize = 0;
            btnPause.FlatStyle = FlatStyle.Flat;
            btnPause.Font = new Font("Segoe UI", 10F);
            btnPause.Location = new Point(18, 492);
            btnPause.Name = "btnPause";
            btnPause.Size = new Size(184, 38);
            btnPause.TabIndex = 10;
            btnPause.TabStop = false;
            btnPause.Text = "Pauza (P)";
            btnPause.UseVisualStyleBackColor = false;
            btnPause.Click += btnPause_Click;
            //
            // lblHelp
            //
            lblHelp.Font = new Font("Segoe UI", 9.5F);
            lblHelp.ForeColor = Color.Silver;
            lblHelp.Location = new Point(18, 376);
            lblHelp.Name = "lblHelp";
            lblHelp.Size = new Size(184, 100);
            lblHelp.TabIndex = 9;
            lblHelp.Text = "İdarəetmə:\r\nox düymələri və ya W A S D\r\n\r\nManeə: +10 xal\r\nSikkə: +50 xal";
            //
            // lblCoins
            //
            lblCoins.Font = new Font("Segoe UI", 11F);
            lblCoins.Location = new Point(18, 328);
            lblCoins.Name = "lblCoins";
            lblCoins.Size = new Size(184, 26);
            lblCoins.TabIndex = 8;
            lblCoins.Text = "Sikkə: 0";
            //
            // lblSpeed
            //
            lblSpeed.Font = new Font("Segoe UI", 11F);
            lblSpeed.Location = new Point(18, 300);
            lblSpeed.Name = "lblSpeed";
            lblSpeed.Size = new Size(184, 26);
            lblSpeed.TabIndex = 7;
            lblSpeed.Text = "Sürət: 0 km/saat";
            //
            // lblLevel
            //
            lblLevel.Font = new Font("Segoe UI", 11F);
            lblLevel.Location = new Point(18, 272);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new Size(184, 26);
            lblLevel.TabIndex = 6;
            lblLevel.Text = "Səviyyə: 1";
            //
            // lblLives
            //
            lblLives.Font = new Font("Segoe UI Symbol", 24F);
            lblLives.ForeColor = Color.DeepPink;
            lblLives.Location = new Point(12, 212);
            lblLives.Name = "lblLives";
            lblLives.Size = new Size(190, 48);
            lblLives.TabIndex = 5;
            lblLives.Text = "♥♥♥";
            //
            // lblBest
            //
            lblBest.Font = new Font("Segoe UI", 11F);
            lblBest.ForeColor = Color.Gold;
            lblBest.Location = new Point(18, 174);
            lblBest.Name = "lblBest";
            lblBest.Size = new Size(184, 26);
            lblBest.TabIndex = 4;
            lblBest.Text = "Rekord: 0";
            //
            // lblScore
            //
            lblScore.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
            lblScore.Location = new Point(12, 116);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(196, 56);
            lblScore.TabIndex = 3;
            lblScore.Text = "0";
            //
            // lblScoreTitle
            //
            lblScoreTitle.Font = new Font("Segoe UI", 10F);
            lblScoreTitle.ForeColor = Color.Silver;
            lblScoreTitle.Location = new Point(18, 94);
            lblScoreTitle.Name = "lblScoreTitle";
            lblScoreTitle.Size = new Size(184, 22);
            lblScoreTitle.TabIndex = 2;
            lblScoreTitle.Text = "XAL";
            //
            // lblDifficulty
            //
            lblDifficulty.Font = new Font("Segoe UI", 10F);
            lblDifficulty.ForeColor = Color.Silver;
            lblDifficulty.Location = new Point(18, 48);
            lblDifficulty.Name = "lblDifficulty";
            lblDifficulty.Size = new Size(184, 22);
            lblDifficulty.TabIndex = 1;
            lblDifficulty.Text = "Çətinlik: Orta";
            //
            // lblPlayer
            //
            lblPlayer.AutoEllipsis = true;
            lblPlayer.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblPlayer.Location = new Point(16, 16);
            lblPlayer.Name = "lblPlayer";
            lblPlayer.Size = new Size(190, 30);
            lblPlayer.TabIndex = 0;
            lblPlayer.Text = "Oyunçu";
            lblPlayer.UseMnemonic = false;
            //
            // tmrGame
            //
            tmrGame.Interval = 15;
            tmrGame.Tick += tmrGame_Tick;
            //
            // GameForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 640);
            Controls.Add(pbGame);
            Controls.Add(pnlInfo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MaximizeBox = false;
            Name = "GameForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Manelərdən qaçan maşın oyunu";
            Deactivate += GameForm_Deactivate;
            KeyDown += GameForm_KeyDown;
            KeyUp += GameForm_KeyUp;
            ((System.ComponentModel.ISupportInitialize)pbGame).EndInit();
            pnlInfo.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pbGame;
        private Panel pnlInfo;
        private Label lblPlayer;
        private Label lblDifficulty;
        private Label lblScoreTitle;
        private Label lblScore;
        private Label lblBest;
        private Label lblLives;
        private Label lblLevel;
        private Label lblSpeed;
        private Label lblCoins;
        private Label lblHelp;
        private Button btnPause;
        private Button btnRestart;
        private Button btnMenu;
        private System.Windows.Forms.Timer tmrGame;
    }
}
