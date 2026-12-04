using System;
using System.Drawing;
using System.Windows.Forms;

namespace Platformer_2D.Entities
{
    public class PatrolEnemy : GameObject
    {
        private Image enemySprite;
        private float leftLimit;
        private float rightLimit;
        private float speed = 2f;

        public PatrolEnemy(float x, float y, float width, float height, float patrolDistance) : base(x, y, width, height)
        {
            leftLimit = x - patrolDistance; // Diperbaiki: tanda minus (-) sudah dipasang dengan benar
            rightLimit = x + patrolDistance;
            Velocity = new PointF(speed, 0);
            LoadSprite();
        }

        private void LoadSprite()
        {
            string spritePath = System.IO.Path.Combine(Application.StartupPath, "Asset", "enemy_slime.png");
            if (System.IO.File.Exists(spritePath))
            {
                enemySprite = Image.FromFile(spritePath);
            }
        }

        public override void Update()
        {
            // Gerakkan musuh sesuai kecepatan horizontal
            Position = new PointF(Position.X + Velocity.X, Position.Y);

            // Logika bolak-balik (patroli) berdasarkan batas jarak
            if (Position.X <= leftLimit)
            {
                Position = new PointF(leftLimit, Position.Y);
                Velocity = new PointF(speed, 0); // Ubah arah ke kanan
            }
            else if (Position.X >= rightLimit)
            {
                Position = new PointF(rightLimit, Position.Y);
                Velocity = new PointF(-speed, 0); // Ubah arah ke kiri
            }
        }

        public override void Draw(Graphics g, float cameraX)
        {
            if (!IsActive) return;

            float drawX = Position.X - cameraX;

            if (enemySprite != null)
            {
                g.DrawImage(enemySprite, drawX, Position.Y, Size.Width, Size.Height);
            }
            else
            {
                // Fallback Vektor Musuh (Kotak Merah) jika gambar tidak ditemukan
                using (SolidBrush brush = new SolidBrush(Color.Red))
                {
                    g.FillRectangle(brush, drawX, Position.Y, Size.Width, Size.Height);
                }
            }
        }
    }
}