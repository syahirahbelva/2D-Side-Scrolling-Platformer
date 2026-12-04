using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using Platformer_2D.Entities;
using Side_Scrolling_Platformer.Services;

namespace Side_Scrolling_Platformer.UI
{
    public class MainGameForm : Form
    {
        // 1. Game Loop Engine & Controls
        private Timer gameTimer;
        private bool goLeft, goRight;

        // 2. Camera & Visual Assets
        private float cameraX = 0f;
        private Image bgImage;
        private List<SparkleParticle> particles = new List<SparkleParticle>();

        // 3. Entity Collections (PBO)
        private PlayerCharacter player;
        private List<Tile> mapTiles = new List<Tile>();
        private List<Coin> coins = new List<Coin>();
        private List<PatrolEnemy> enemies = new List<PatrolEnemy>();

        // 4. Game States
        private int score = 0;
        private string currentLevel = "WORLD 1-1";
        private bool isGameOver = false;
        private bool scoreSubmitted = false;
        private bool hasSavedScore = false;
        private Random rng = new Random();

        // 5. Challenge System (Lightweight)
        private int gameTimer_Seconds = 0;
        private int frameCounter = 0;
        private int enemiesDefeated = 0;
        private int coinsCollected = 0;
        private int totalCoins = 0;
        private bool timeChallengeComplete = false;
        private bool coinChallengeComplete = false;
        private bool enemyChallengeComplete = false;
        private const int ENEMY_CHALLENGE_TARGET = 5;
        private const int TIME_CHALLENGE_SECONDS = 60;

        // 6. Optimization: Cached Fonts & Brushes (Prevent GC Pressure)
        private Font hudFont;
        private Font challengeFont;
        private Font bigFont;
        private Font subFont;
        private SolidBrush panelBrush;
        private SolidBrush overlayBrush;

        private class SparkleParticle
        {
            public PointF Pos;
            public PointF Vel;
            public Color Color;
            public int Life;
            public float Size;
        }

        public MainGameForm()
        {
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

            this.Size = new Size(800, 600);
            this.Text = "2D Platformer - Syahira";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(25, 18, 45);

            this.Load += MainGameForm_Load;
            this.KeyDown += MainGameForm_KeyDown;
            this.KeyUp += MainGameForm_KeyUp;
            this.Paint += MainGameForm_Paint;
        }

        private void MainGameForm_Load(object sender, EventArgs e)
        {
            string bgPath = Path.Combine(Application.StartupPath, "Asset", "Bg_Side_Scrolling_Platformer.jpg");
            if (File.Exists(bgPath)) bgImage = Image.FromFile(bgPath);

            // Initialize cached fonts and brushes (Optimization)
            hudFont = new Font("Consolas", 11, FontStyle.Bold);
            challengeFont = new Font("Consolas", 9, FontStyle.Bold);
            bigFont = new Font("Consolas", 28, FontStyle.Bold);
            subFont = new Font("Consolas", 13, FontStyle.Bold);
            panelBrush = new SolidBrush(Color.FromArgb(140, 15, 15, 30));
            overlayBrush = new SolidBrush(Color.FromArgb(180, 0, 0, 0));

            player = new PlayerCharacter(100, 350);
            GenerateLevelMap();

            gameTimer = new Timer();
            gameTimer.Interval = 16; // ~60 FPS
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();
        }

        private void GenerateLevelMap()
        {
            mapTiles.Clear();
            coins.Clear();
            enemies.Clear();

            // Reset Challenge Tracking
            gameTimer_Seconds = 0;
            frameCounter = 0;
            enemiesDefeated = 0;
            coinsCollected = 0;
            timeChallengeComplete = false;
            coinChallengeComplete = false;
            enemyChallengeComplete = false;

            int tileSize = 40;
            int groundY = this.ClientSize.Height - 80;

            // Tanah Panjang (Ground Level)
            for (int i = 0; i < 40; i++)
            {
                mapTiles.Add(new Tile(i * tileSize, groundY, tileSize, tileSize));
                mapTiles.Add(new Tile(i * tileSize, groundY + tileSize, tileSize, tileSize));
            }

            // Platform Melayang
            mapTiles.Add(new Tile(300, groundY - 100, tileSize, tileSize));
            mapTiles.Add(new Tile(340, groundY - 100, tileSize, tileSize));
            mapTiles.Add(new Tile(380, groundY - 100, tileSize, tileSize));

            mapTiles.Add(new Tile(600, groundY - 160, tileSize, tileSize));
            mapTiles.Add(new Tile(640, groundY - 160, tileSize, tileSize));

            // Sebarkan Koin
            coins.Add(new Coin(310, groundY - 140));
            coins.Add(new Coin(350, groundY - 140));
            coins.Add(new Coin(390, groundY - 140));
            coins.Add(new Coin(610, groundY - 200));
            totalCoins = 4; // Track total coins

            // Tambahkan Musuh Patroli
            enemies.Add(new PatrolEnemy(450, groundY - 32, 40, 32, 180));
            enemies.Add(new PatrolEnemy(800, groundY - 32, 40, 32, 200));
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (!isGameOver)
            {
                // 1. Input Horisontal
                player.Velocity = new PointF(0, player.Velocity.Y);
                if (goLeft) player.Velocity = new PointF(-player.Speed, player.Velocity.Y);
                if (goRight) player.Velocity = new PointF(player.Speed, player.Velocity.Y);

                // 2. Update Fisika Player
                player.Update();
                if (player.Position.X < 0) player.Position = new PointF(0, player.Position.Y);

                // 3. Collision dengan Tile
                HandleTileCollisions();

                // 4. Update Musuh & Koin
                UpdateEnemiesAndCoins();

                // 5. Update Kamera & Partikel
                cameraX = player.Position.X - (this.ClientSize.Width / 3f);
                if (cameraX < 0) cameraX = 0;
                UpdateParticles();

                // 6. Update Challenge System (Lightweight - Update every 60 frames = 1 second)
                frameCounter++;
                if (frameCounter >= 60)
                {
                    frameCounter = 0;
                    gameTimer_Seconds++;
                    CheckChallengeCompletion();
                }

                // 7. Cek Jatuh ke Jurang
                if (player.Position.Y > this.ClientSize.Height + 100)
                {
                    player.Lives--;
                    if (player.Lives <= 0)
                    {
                        player.Lives = 0;
                        TriggerGameOver();
                    }
                    else
                    {
                        RespawnPlayer();
                    }
                }
            }

            this.Invalidate();
        }

        private void HandleTileCollisions()
        {
            player.IsGrounded = false;
            RectangleF playerBounds = player.GetBounds();

            foreach (var tile in mapTiles)
            {
                RectangleF tileBounds = tile.GetBounds();

                if (playerBounds.IntersectsWith(tileBounds))
                {
                    // Mendarat di atas Tile
                    if (player.Velocity.Y > 0 && playerBounds.Bottom - player.Velocity.Y <= tileBounds.Top + 12)
                    {
                        player.Position = new PointF(player.Position.X, tileBounds.Top - player.Size.Height);
                        player.Velocity = new PointF(player.Velocity.X, 0);
                        player.IsGrounded = true;
                        playerBounds = player.GetBounds();
                    }
                    // Benturan Kepala dari Bawah
                    else if (player.Velocity.Y < 0 && playerBounds.Top - player.Velocity.Y >= tileBounds.Bottom - 12)
                    {
                        player.Position = new PointF(player.Position.X, tileBounds.Bottom);
                        player.Velocity = new PointF(player.Velocity.X, 0);
                        playerBounds = player.GetBounds();
                    }
                }
            }
        }

        private void UpdateEnemiesAndCoins()
        {
            foreach (var coin in coins)
            {
                if (!coin.IsActive) continue;

                if (player.CollidesWith(coin))
                {
                    coin.IsActive = false;
                    score += 100;
                    player.Coins++;
                    coinsCollected++;
                    SpawnSparkles(new PointF(coin.Position.X + 12, coin.Position.Y + 12), Color.Gold, 15);
                }
            }

            foreach (var enemy in enemies)
            {
                if (!enemy.IsActive) continue;
                enemy.Update();

                if (player.CollidesWith(enemy))
                {
                    // Stomp Kill dari Atas
                    if (player.Velocity.Y > 0 && player.Position.Y + player.Size.Height <= enemy.Position.Y + 18)
                    {
                        enemy.IsActive = false;
                        player.Velocity = new PointF(player.Velocity.X, player.JumpForce * 0.7f);
                        score += 200;
                        enemiesDefeated++;
                        SpawnSparkles(new PointF(enemy.Position.X + 20, enemy.Position.Y + 16), Color.Crimson, 18);
                    }
                    else
                    {
                        player.Lives--;
                        if (player.Lives <= 0)
                        {
                            player.Lives = 0;
                            TriggerGameOver();
                        }
                        else
                        {
                            RespawnPlayer();
                        }
                        break;
                    }
                }
            }
        }

        private void SpawnSparkles(PointF origin, Color color, int count)
        {
            // Optimization: Limit particle count if too many exist
            if (particles.Count > 200) return;

            // Further limit if actively spawning (prevent overload)
            int actualCount = Math.Min(count, 10);

            for (int i = 0; i < actualCount; i++)
            {
                particles.Add(new SparkleParticle
                {
                    Pos = origin,
                    Vel = new PointF((float)(rng.NextDouble() * 6 - 3), (float)(rng.NextDouble() * 6 - 4)),
                    Color = color,
                    Life = rng.Next(15, 30),
                    Size = rng.Next(3, 7)
                });
            }
        }

        private void UpdateParticles()
        {
            // Optimize: Use for loop with backwards iteration for efficient removal
            for (int i = particles.Count - 1; i >= 0; i--)
            {
                var p = particles[i];
                p.Pos = new PointF(p.Pos.X + p.Vel.X, p.Pos.Y + p.Vel.Y);
                p.Vel = new PointF(p.Vel.X * 0.98f, p.Vel.Y + 0.1f); // Gravity & drag
                p.Life--;
                if (p.Life <= 0) particles.RemoveAt(i);
            }
        }

        private void RespawnPlayer()
        {
            player.Position = new PointF(100, 350);
            player.Velocity = new PointF(0, 0);
        }

        private void MainGameForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            g.SmoothingMode = SmoothingMode.None; // Faster rendering

            // 1. Parallax Background
            if (bgImage != null)
            {
                int w = this.ClientSize.Width;
                int h = this.ClientSize.Height;
                float scroll = (cameraX * 0.3f) % w;
                g.DrawImage(bgImage, (int)(-scroll), 0, w, h);
                g.DrawImage(bgImage, (int)(w - scroll), 0, w, h);
            }

            // 2. Render Entities (Early exit if many particles to reduce draw calls)
            foreach (var tile in mapTiles) tile.Draw(g, cameraX);
            foreach (var coin in coins) if (coin.IsActive) coin.Draw(g, cameraX);
            foreach (var enemy in enemies) if (enemy.IsActive) enemy.Draw(g, cameraX);
            if (!isGameOver) player?.Draw(g, cameraX);

            // 3. Render Particles (Optimize: Batch render if possible)
            if (particles.Count > 0)
            {
                foreach (var p in particles)
                {
                    g.FillEllipse(Brushes.White, p.Pos.X - cameraX, p.Pos.Y, p.Size, p.Size);
                }
            }

            // 4. Render HUD
            DrawHUD(g);
        }

        private void DrawHUD(Graphics g)
        {
            g.FillRectangle(panelBrush, 10, 10, this.ClientSize.Width - 20, 70);

            int currentLives = player != null ? player.Lives : 0;
            int currentCoins = player != null ? player.Coins : 0;

            // HUD Line 1
            g.DrawString($"LIVES: {currentLives}", hudFont, Brushes.LightCoral, 25, 18);
            g.DrawString($"COINS: {currentCoins}/{totalCoins}", hudFont, Brushes.Gold, 160, 18);
            g.DrawString($"SCORE: {score}", hudFont, Brushes.White, 300, 18);
            g.DrawString(currentLevel, hudFont, Brushes.Plum, this.ClientSize.Width - 130, 18);

            // Challenge Info - Line 2
            string timeStatus = timeChallengeComplete ? "✓" : gameTimer_Seconds + "s";
            string enemyStatus = enemyChallengeComplete ? "✓" : enemiesDefeated + "/" + ENEMY_CHALLENGE_TARGET;
            string coinStatus = coinChallengeComplete ? "✓" : coinsCollected + "/" + totalCoins;

            g.DrawString($"⏱ TIME: {timeStatus}", challengeFont, Brushes.Cyan, 25, 42);
            g.DrawString($"🗡 ENEMIES: {enemyStatus}", challengeFont, Brushes.LimeGreen, 200, 42);
            g.DrawString($"💰 COLLECT ALL: {coinStatus}", challengeFont, Brushes.Yellow, 400, 42);

            if (isGameOver)
            {
                g.FillRectangle(overlayBrush, 0, 0, this.ClientSize.Width, this.ClientSize.Height);

                string overText = "GAME OVER";
                string retryText = "Tekan [R] untuk Restart  |  [ESC] ke Menu";
                SizeF s1 = g.MeasureString(overText, bigFont);
                SizeF s2 = g.MeasureString(retryText, subFont);

                g.DrawString(overText, bigFont, Brushes.Crimson, (this.ClientSize.Width - s1.Width) / 2, 220);
                g.DrawString(retryText, subFont, Brushes.White, (this.ClientSize.Width - s2.Width) / 2, 280);
            }
        }

        private void MainGameForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.A || e.KeyCode == Keys.Left) goLeft = true;
            if (e.KeyCode == Keys.D || e.KeyCode == Keys.Right) goRight = true;
            if (e.KeyCode == Keys.W || e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
            {
                player?.Jump();
            }

            if (e.KeyCode == Keys.R && isGameOver)
            {
                hasSavedScore = false;
                scoreSubmitted = false;
                player.Lives = 3;
                player.Coins = 0;
                score = 0;
                isGameOver = false;
                GenerateLevelMap();
                RespawnPlayer();
            }

            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void MainGameForm_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.A || e.KeyCode == Keys.Left) goLeft = false;
            if (e.KeyCode == Keys.D || e.KeyCode == Keys.Right) goRight = false;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (gameTimer != null) { gameTimer.Stop(); gameTimer.Dispose(); }
            bgImage?.Dispose();

            // Cleanup cached resources
            hudFont?.Dispose();
            challengeFont?.Dispose();
            bigFont?.Dispose();
            subFont?.Dispose();
            panelBrush?.Dispose();
            overlayBrush?.Dispose();
        }

        private void ShowPlayerNameInputDialog()
        {
            using (PlayerNameInputForm inputForm = new PlayerNameInputForm(score))
            {
                if (inputForm.ShowDialog(this) == DialogResult.OK)
                {
                    ScoreManager.SaveScore(inputForm.PlayerName, score);
                    scoreSubmitted = true;
                    MessageBox.Show($"Score {score} berhasil disimpan atas nama {inputForm.PlayerName}!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
        }

        private void TriggerGameOver()
        {
            isGameOver = true;

            if (!hasSavedScore)
            {
                hasSavedScore = true;

                // Tampilkan form input nama pemain
                using (PlayerNameInputForm inputForm = new PlayerNameInputForm(score))
                {
                    if (inputForm.ShowDialog(this) == DialogResult.OK)
                    {
                        ScoreManager.SaveScore(inputForm.PlayerName, score);
                    }
                }

                // Buka langsung papan skor
                HighScoreForm scoreForm = new HighScoreForm();
                scoreForm.ShowDialog(this);
            }
        }

        private void CheckChallengeCompletion()
        {
            // Challenge 1: Time Challenge (60 seconds)
            if (!timeChallengeComplete && gameTimer_Seconds >= TIME_CHALLENGE_SECONDS)
            {
                timeChallengeComplete = true;
                score += 500;
            }

            // Challenge 2: Coin Challenge (Collect all coins)
            if (!coinChallengeComplete && coinsCollected >= totalCoins && totalCoins > 0)
            {
                coinChallengeComplete = true;
                score += 300;
            }

            // Challenge 3: Enemy Defeat Challenge (Defeat 5 enemies)
            if (!enemyChallengeComplete && enemiesDefeated >= ENEMY_CHALLENGE_TARGET)
            {
                enemyChallengeComplete = true;
                score += 400;
            }
        }
    }
}