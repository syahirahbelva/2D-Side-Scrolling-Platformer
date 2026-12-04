using System;
using System.Drawing;
using System.Windows.Forms;

namespace Platformer_2D.Entities
{
    public class Coin : GameObject
    {
        private Image coinSprite;

        // Menggunakan ukuran standar koin 24x24 pixel
        public Coin(float x, float y) : base(x, y, 24, 24)
        {
            LoadSprite();
        }

        private void LoadSprite()
        {
            string spritePath = System.IO.Path.Combine(Application.StartupPath, "Asset", "coin.png");
            if (System.IO.File.Exists(spritePath))
            {
                coinSprite = Image.FromFile(spritePath);
            }
        }

        public override void Update()
        {
            // Koin statis / diam
        }

        public override void Draw(Graphics g, float cameraX)
        {
            if (!IsActive) return;

            float drawX = Position.X - cameraX;

            if (coinSprite != null)
            {
                g.DrawImage(coinSprite, drawX, Position.Y, Size.Width, Size.Height);
            }
            else
            {
                // Fallback Vektor Koin (Lingkaran Emas)
                using (SolidBrush brush = new SolidBrush(Color.Gold))
                {
                    g.FillEllipse(brush, drawX, Position.Y, Size.Width, Size.Height);
                }
            }
        }
    }
}