using System;
using System.Drawing;
using System.Windows.Forms;

namespace Platformer_2D.Entities
{
    public class Tile : GameObject
    {
        private Image tileSprite;

        public Tile(float x, float y, float width, float height) : base(x, y, width, height)
        {
            LoadSprite();
        }

        private void LoadSprite()
        {
            string spritePath = System.IO.Path.Combine(Application.StartupPath, "Asset", "tile_ground.png");
            if (System.IO.File.Exists(spritePath))
            {
                tileSprite = Image.FromFile(spritePath);
            }
        }

        public override void Update()
        {
            // Tile statis / diam
        }

        public override void Draw(Graphics g, float cameraX)
        {
            if (!IsActive) return;

            float drawX = Position.X - cameraX;

            if (tileSprite != null)
            {
                g.DrawImage(tileSprite, drawX, Position.Y, Size.Width, Size.Height);
            }
            else
            {
                // Fallback Vektor Tile (Kotak Hijau Tanah)
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(100, 200, 100)))
                {
                    g.FillRectangle(brush, drawX, Position.Y, Size.Width, Size.Height);
                }
            }
        }
    }
}