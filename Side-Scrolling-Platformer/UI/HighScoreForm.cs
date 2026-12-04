using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Side_Scrolling_Platformer.Services;

namespace Side_Scrolling_Platformer.UI
{
    public partial class HighScoreForm : Form
    {
        private Button btnBack;
        private List<ScoreEntry> scores;
        private const int HEADER_Y = 150;
        private const int START_ROW_Y = 220;
        private const int ROW_HEIGHT = 65;
        private const int LEFT_MARGIN = 60;
        private const int RIGHT_MARGIN = 50;

        public HighScoreForm()
        {
            InitializeComponent();
            LoadScores();
        }

        private void InitializeComponent()
        {
            this.ClientSize = new Size(1000, 850);
            this.Text = "Side Scrolling Platformer - Hall of Fame";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(28, 12, 40);
            this.DoubleBuffered = true;

            // Tombol Kembali
            btnBack = new Button
            {
                Text = "KEMBALI KE MENU",
                Font = new Font("Consolas", 12, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(20, 30, 50),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(250, 45),
                Location = new Point((this.ClientSize.Width - 250) / 2, 760),
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(92, 196, 255);
            btnBack.FlatAppearance.BorderSize = 3;

            btnBack.MouseEnter += (s, e) =>
            {
                btnBack.BackColor = Color.FromArgb(92, 196, 255);
                btnBack.ForeColor = Color.Black;
            };

            btnBack.MouseLeave += (s, e) =>
            {
                btnBack.BackColor = Color.FromArgb(20, 30, 50);
                btnBack.ForeColor = Color.White;
            };

            btnBack.Click += (s, e) => this.Close();

            this.Controls.Add(btnBack);
            this.Paint += HighScoreForm_Paint;
        }

        private void LoadScores()
        {
            scores = ScoreManager.LoadScores();
        }

        private void HighScoreForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Gambar background image
            string bgPath = System.IO.Path.Combine(Application.StartupPath, "Asset", "Bg_Side_Scrolling_Platformer.jpg");
            if (System.IO.File.Exists(bgPath))
            {
                using (Image bg = Image.FromFile(bgPath))
                {
                    g.DrawImage(bg, 0, 0, this.ClientSize.Width, this.ClientSize.Height);
                }
            }

            // Dark overlay untuk readability
            using (SolidBrush overlayBrush = new SolidBrush(Color.FromArgb(100, 0, 0, 0)))
            {
                g.FillRectangle(overlayBrush, 0, 0, this.ClientSize.Width, this.ClientSize.Height);
            }

            // Gambar Garis Tepi Neon (Gold Pen)
            using (Pen neonPen = new Pen(Color.FromArgb(255, 214, 102), 4))
            {
                g.DrawRectangle(neonPen, 10, 10, this.ClientSize.Width - 20, this.ClientSize.Height - 20);
            }

            // Inner decorative border
            using (Pen innerPen = new Pen(Color.FromArgb(92, 196, 255), 2))
            {
                g.DrawRectangle(innerPen, 20, 20, this.ClientSize.Width - 40, this.ClientSize.Height - 40);
            }

            // Title Banner
            using (Font titleFont = new Font("Consolas", 36, FontStyle.Bold))
            using (SolidBrush titleBrush = new SolidBrush(Color.FromArgb(255, 214, 102)))
            using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(0, 0, 0)))
            {
                string title = "HALL OF FAME";
                SizeF size = g.MeasureString(title, titleFont);
                float titleX = (this.ClientSize.Width - size.Width) / 2;
                float titleY = 35;

                // Shadow effect
                g.DrawString(title, titleFont, shadowBrush, titleX + 2, titleY + 2);
                g.DrawString(title, titleFont, titleBrush, titleX, titleY);
            }

            // Subtitle
            using (Font subFont = new Font("Segoe UI", 14, FontStyle.Bold))
            using (SolidBrush subBrush = new SolidBrush(Color.FromArgb(255, 143, 199)))
            {
                string sub = "— TOP 5 PEMAIN TERBAIK —";
                SizeF size = g.MeasureString(sub, subFont);
                g.DrawString(sub, subFont, subBrush, (this.ClientSize.Width - size.Width) / 2, 95);
            }

            // Header Tabel dengan background
            using (SolidBrush headerBgBrush = new SolidBrush(Color.FromArgb(50, 30, 70)))
            {
                g.FillRectangle(headerBgBrush, LEFT_MARGIN, HEADER_Y - 10, this.ClientSize.Width - LEFT_MARGIN - RIGHT_MARGIN, 50);
            }

            using (Font headerFont = new Font("Consolas", 13, FontStyle.Bold))
            using (SolidBrush headerBrush = new SolidBrush(Color.FromArgb(255, 214, 102)))
            {
                g.DrawString("RANK", headerFont, headerBrush, LEFT_MARGIN + 20, HEADER_Y);
                g.DrawString("NAMA PEMAIN", headerFont, headerBrush, LEFT_MARGIN + 120, HEADER_Y);
                g.DrawString("SKOR", headerFont, headerBrush, LEFT_MARGIN + 450, HEADER_Y);
                g.DrawString("TANGGAL", headerFont, headerBrush, LEFT_MARGIN + 650, HEADER_Y);

                // Header divider line
                using (Pen linePen = new Pen(Color.FromArgb(255, 214, 102), 2))
                {
                    g.DrawLine(linePen, LEFT_MARGIN, HEADER_Y + 40, this.ClientSize.Width - RIGHT_MARGIN, HEADER_Y + 40);
                }
            }

            // Render Daftar Skor (Max 5 entries)
            int maxScores = Math.Min(scores.Count, 5);
            using (Font rowFont = new Font("Consolas", 12, FontStyle.Bold))
            using (Font medalFont = new Font("Consolas", 14, FontStyle.Bold))
            {
                for (int i = 0; i < maxScores; i++)
                {
                    int rowY = START_ROW_Y + (i * ROW_HEIGHT);
                    ScoreEntry score = scores[i];

                    // Determine colors based on rank
                    Color rankColor;
                    string medal = "";

                    if (i == 0)
                    {
                        rankColor = Color.FromArgb(255, 214, 102);  // Gold
                        medal = "🥇";
                    }
                    else if (i == 1)
                    {
                        rankColor = Color.FromArgb(192, 192, 192); // Silver
                        medal = "🥈";
                    }
                    else if (i == 2)
                    {
                        rankColor = Color.FromArgb(205, 127, 50);  // Bronze
                        medal = "🥉";
                    }
                    else
                    {
                        rankColor = Color.White;
                        medal = "";
                    }

                    // Background highlight untuk top 3
                    if (i < 3)
                    {
                        using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(45, 35, 60)))
                        {
                            g.FillRectangle(bgBrush, LEFT_MARGIN, rowY - 8, this.ClientSize.Width - LEFT_MARGIN - RIGHT_MARGIN, ROW_HEIGHT - 10);
                        }
                    }
                    else
                    {
                        using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(30, 20, 45)))
                        {
                            g.FillRectangle(bgBrush, LEFT_MARGIN, rowY - 8, this.ClientSize.Width - LEFT_MARGIN - RIGHT_MARGIN, ROW_HEIGHT - 10);
                        }
                    }

                    // Rank dengan medal
                    string rankText = medal != "" ? medal + " #" + (i + 1) : "#" + (i + 1);

                    using (SolidBrush rankBrush = new SolidBrush(rankColor))
                    {
                        g.DrawString(rankText, medalFont, rankBrush, LEFT_MARGIN + 15, rowY);
                        g.DrawString(score.PlayerName, rowFont, rankBrush, LEFT_MARGIN + 120, rowY + 2);
                    }

                    // Score dengan warna hijau/cyan yang lebih terang
                    using (SolidBrush scoreBrush = new SolidBrush(Color.FromArgb(102, 255, 178)))
                    {
                        g.DrawString(score.Score.ToString("N0"), rowFont, scoreBrush, LEFT_MARGIN + 450, rowY + 2);
                    }

                    // Date dengan warna abu-abu
                    using (SolidBrush dateBrush = new SolidBrush(Color.FromArgb(180, 180, 180)))
                    {
                        g.DrawString(score.Date, rowFont, dateBrush, LEFT_MARGIN + 650, rowY + 2);
                    }

                    // Row divider
                    using (Pen dividerPen = new Pen(Color.FromArgb(80, 70, 100), 1))
                    {
                        g.DrawLine(dividerPen, LEFT_MARGIN, rowY + ROW_HEIGHT - 10, this.ClientSize.Width - RIGHT_MARGIN, rowY + ROW_HEIGHT - 10);
                    }
                }
            }

            // Footer info
            if (scores.Count == 0)
            {
                using (Font emptyFont = new Font("Consolas", 14, FontStyle.Bold))
                using (SolidBrush emptyBrush = new SolidBrush(Color.FromArgb(200, 100, 150)))
                {
                    string emptyText = "BELUM ADA SKOR. MAINKAN GAME!";
                    SizeF emptySize = g.MeasureString(emptyText, emptyFont);
                    g.DrawString(emptyText, emptyFont, emptyBrush, (this.ClientSize.Width - emptySize.Width) / 2, 450);
                }
            }
        }
    }
}
