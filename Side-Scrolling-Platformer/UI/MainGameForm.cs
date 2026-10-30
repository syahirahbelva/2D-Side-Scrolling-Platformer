using System;
using System.Drawing;
using System.Windows.Forms;

namespace Side_Scrolling_Platformer.UI
{
    public class MainGameForm : Form
    {
        public MainGameForm()
        {
            this.Text = "Side Scrolling Platformer";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.Black;
            this.DoubleBuffered = true;
            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape) this.Close();
            };
        }
    }
}