using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Media;
namespace Side_Scrolling_Platformer.UI
{
    public partial class MenuFormSyahira : Form
    {
        // Declaring Custom UI Components

        private Button btnStart;
        private Button btnInstructions;
        private Button btnLeaderboard;
        private Button btnExit;
        private Button btnMusic;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel cardPanel;
        // Pemutar backsound menggunakan SoundPlayer Windows.
        // File WAV dibuat dari lagu yang diberikan dan volumenya sudah diturunkan ke sekitar 50%.
        private SoundPlayer musicPlayer;
        private bool musicIsPlaying = false;

        public MenuFormSyahira()
        {
            InitializeComponentCustom();
            PlayBackgroundMusic();
            this.FormClosed += MenuFormSyahira_FormClosed;
        }
        private void InitializeComponentCustom()
        {
            // -------------------------------------------------------------
            // 1. Pengaturan Properti Utama Form
            // -------------------------------------------------------------
            this.Size = new Size(800, 600);
            this.Text = "Side Scrolling - Main Menu";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(28, 12, 40); // Deep Purple Theme
                                                         // Aktifkan DoubleBuffering untuk mencegah kedipan (flicker) saat
            //rendering GDI+
            this.DoubleBuffered = true;
            // -------------------------------------------------------------
            // 2. Judul Utama & Subtitle (Cyberpunk / Sci-Fi Typography)
            // -------------------------------------------------------------
            lblTitle = new Label
            {
                Text = "SIDE SCROLLING PLATFORMER - SYAHIRA",
                Font = new Font("Consolas", 25, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 214, 102), 
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(150, 70)
            };
            lblSubtitle = new Label
            {
                Text = "— CLASSIC JUMP AND RUN  —",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 143, 199), 
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(260, 125)
            };
            // -------------------------------------------------------------
            // 3. Container Card / Glass Panel (Wadah Semi-Transparan)
            // -------------------------------------------------------------
            cardPanel = new Panel

            {
                Size = new Size(300, 360),
                Location = new Point(250, 150),
                BackColor = Color.FromArgb(40, 20, 25, 45) // Translucent Layer
            };
            // -------------------------------------------------------------
            // 4. Inisialisasi Tombol Kustom dengan Efek Hover
            // -------------------------------------------------------------
            btnStart = CreateCustomButton("START GAME", new Point(50, 30),
            Color.FromArgb(166, 102, 255));
            btnInstructions = CreateCustomButton("CONTROLS", new Point(50, 90),
            Color.FromArgb(255, 122, 89));
            btnLeaderboard = CreateCustomButton("LEADERBOARD", new Point(50, 150),
            Color.FromArgb(102, 255, 178));
            btnExit = CreateCustomButton("EXIT GAME", new Point(50, 210),
            Color.FromArgb(92, 196, 255));
            btnMusic = CreateCustomButton("MUSIC: ON", new Point(50, 270),
            Color.FromArgb(255, 105, 180));
            btnMusic.Size = new Size(200, 40);
            // Menghubungkan Event Handler Klik
            btnStart.Click += BtnStart_Click;
            btnInstructions.Click += BtnInstructions_Click;
            btnLeaderboard.Click += BtnLeaderboard_Click;
            btnExit.Click += BtnExit_Click;
            btnMusic.Click += BtnMusic_Click;
            // Memasukkan Tombol ke dalam Card Panel
            cardPanel.Controls.Add(btnStart);
            cardPanel.Controls.Add(btnInstructions);
            cardPanel.Controls.Add(btnLeaderboard);
            cardPanel.Controls.Add(btnExit);
            cardPanel.Controls.Add(btnMusic);
            // Memasukkan Komponen Utama ke Form
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblSubtitle);
            this.Controls.Add(cardPanel);
        }
        // -----------------------------------------------------------------
        // Helper Method: Pembuat Tombol Custom Flat dengan Efek Hover
        // -----------------------------------------------------------------
        private Button CreateCustomButton(string text, Point location, Color
        accentColor)
        {
            Button btn = new Button
            {
                Text = text,
                Location = location,
                Size = new Size(200, 40),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Consolas", 11, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(20, 30, 50),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.BorderColor = accentColor;
            // Event saat kursor mouse masuk ke area tombol (Hover In)
            btn.MouseEnter += (s, e) =>

            {
                btn.BackColor = accentColor;
                btn.ForeColor = Color.Black;
            };
            // Event saat kursor mouse keluar dari area tombol (Hover Out)
            btn.MouseLeave += (s, e) =>
            {
                btn.BackColor = Color.FromArgb(20, 30, 50);
                btn.ForeColor = Color.White;
            };
            return btn;
        }
        // -----------------------------------------------------------------
        // Logic Event Handler
        // -----------------------------------------------------------------
        private void BtnStart_Click(object sender, EventArgs e)
        {
            MainGameForm gameForm = new MainGameForm();
            this.Hide();
            gameForm.ShowDialog();
            this.Show(); // Menampilkan kembali menu utama setelah game ditutup
        }

        private void PlayBackgroundMusic()
        {
            try
            {
                string musicPath = System.IO.Path.Combine(
                    Application.StartupPath,
                    "Asset",
                    "backsound.wav"
                );

                if (!System.IO.File.Exists(musicPath))
                {
                    MessageBox.Show(
                        "File backsound.wav tidak ditemukan di folder Asset.",
                        "Backsound",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                if (musicPlayer != null)
                {
                    musicPlayer.Stop();
                    musicPlayer.Dispose();
                }

                musicPlayer = new SoundPlayer(musicPath);
                musicPlayer.Load();
                musicPlayer.PlayLooping();
                musicIsPlaying = true;
                btnMusic.Text = "MUSIC: ON";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Backsound tidak dapat diputar.\n\n" + ex.Message,
                    "Backsound",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void StopBackgroundMusic()
        {
            if (musicPlayer != null)
            {
                musicPlayer.Stop();
                musicPlayer.Dispose();
                musicPlayer = null;
            }
            musicIsPlaying = false;
        }

        private void BtnMusic_Click(object sender, EventArgs e)
        {
            if (musicPlayer == null)
            {
                PlayBackgroundMusic();
                return;
            }

            if (musicIsPlaying)
            {
                musicPlayer.Stop();
                musicIsPlaying = false;
                btnMusic.Text = "MUSIC: OFF";
            }
            else
            {
                musicPlayer.PlayLooping();
                musicIsPlaying = true;
                btnMusic.Text = "MUSIC: ON";
            }
        }

        private void MenuFormSyahira_FormClosed(object sender, FormClosedEventArgs e)
        {
            StopBackgroundMusic();
        }

        private void BtnInstructions_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
            "PETUNJUK KONTROL:\n\n" +
            "• [W, A, S, D] / [Panah] : Bergerak\n" +
            "• [Spasi] : Tembak Senjata\n" +
            "• [Esc] : Pause Game\n\n" +
            "• [Shift] : Lari\n" +
            "• [M] : Membuka map / minimap\n" +

            "Hancurkan semua musuh dan bertahan hiduplah! karena dunia ini keras",
            "Petunjuk Permainan",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
            );
        }

        private void BtnLeaderboard_Click(object sender, EventArgs e)
        {
            HighScoreForm highScoreForm = new HighScoreForm();
            highScoreForm.ShowDialog();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }


        // -----------------------------------------------------------------
        // Drawing GDI+: Menggambar Frame Border Neon di Sekeliling Form
        // -----------------------------------------------------------------
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;


            // 1. Memuat & menggambar background image
            string bgPath = System.IO.Path.Combine(Application.StartupPath, "Asset", "Bg_Side_Scrolling_Platformer.jpg");
            if (System.IO.File.Exists(bgPath))
            {
                using (Image bg = Image.FromFile(bgPath))
                {
                    g.DrawImage(bg, 0, 0, this.ClientSize.Width, this.ClientSize.Height);
                }
            }


            // 2. Menggambar Garis Tepi Neon (Cyan Pen)
            using (Pen neonPen = new Pen(Color.FromArgb(255, 214, 102), 3))
            {
                g.DrawRectangle(neonPen, 10, 10, this.ClientSize.Width - 20, this.ClientSize.Height - 20);
            }
        }

        private void MenuFormSyahira_Load(object sender, EventArgs e)
        {

        }
    }
}