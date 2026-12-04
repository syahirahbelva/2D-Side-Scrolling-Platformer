using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Platformer_2D.Entities
{
    public class PlayerCharacter : GameObject
    {
        private Image playerSprite;
        private float gravity = 0.65f;
        private float maxFallSpeed = 15f;
        private bool facingRight = true;

        public float Speed { get; set; } = 5.5f;
        public float JumpForce { get; set; } = -13.5f;
        public bool IsGrounded { get; set; } = false;
        public int Lives { get; set; } = 3;
        public int Coins { get; set; } = 0;

        public PlayerCharacter(float x, float y) : base(x, y, 36, 48)
        {
            LoadSprite();
        }

        private void LoadSprite()
        {
            string spritePath = Path.Combine(Application.StartupPath, "Asset", "player.png");
            if (File.Exists(spritePath))
            {
                playerSprite = Image.FromFile(spritePath);
            }
        }

        public void Jump()
        {
            if (IsGrounded)
            {
                Velocity = new PointF(Velocity.X, JumpForce);
                IsGrounded = false;
            }
        }

        public override void Update()
        {
            if (Velocity.X > 0) facingRight = true;
            else if (Velocity.X < 0) facingRight = false;

            float newVelY = Velocity.Y + gravity;
            if (newVelY > maxFallSpeed) newVelY = maxFallSpeed;
            Velocity = new PointF(Velocity.X, newVelY);

            Position = new PointF(Position.X + Velocity.X, Position.Y + Velocity.Y);
        }

        public override void Draw(Graphics g, float cameraX)
        {
            if (!IsActive) return;

            float drawX = Position.X - cameraX;

            if (playerSprite != null)
            {
                if (facingRight)
                {
                    g.DrawImage(playerSprite, drawX, Position.Y, Size.Width, Size.Height);
                }
                else
                {
                    g.DrawImage(playerSprite, drawX + Size.Width, Position.Y, -Size.Width, Size.Height);
                }
            }
            else
            {
                using (SolidBrush brush = new SolidBrush(Color.Cyan))
                {
                    g.FillRectangle(brush, drawX, Position.Y, Size.Width, Size.Height);
                }
            }
        }
    }
}