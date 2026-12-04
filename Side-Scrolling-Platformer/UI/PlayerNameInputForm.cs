using System;
using System.Drawing;
using System.Windows.Forms;

namespace Side_Scrolling_Platformer.UI
{
    public class PlayerNameInputForm : Form
    {
        private TextBox txtPlayerName;
        private Button btnSubmit;
        private Button btnCancel;
        public string PlayerName { get; private set; }

        public PlayerNameInputForm(int score)
        {
            this.InitializeComponent(score);
        }

        private void InitializeComponent(int score)
        {
            this.ClientSize = new Size(400, 250);
            this.Text = "Masukkan Nama Pemain";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(28, 12, 40);
            this.DoubleBuffered = true;

            // Label Score
            Label lblScore = new Label
            {
                Text = "Score: " + score.ToString("N0"),
                Font = new Font("Consolas", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(102, 255, 178),
                AutoSize = true,
                Location = new Point(100, 30),
                BackColor = Color.Transparent
            };

            // Label untuk input nama
            Label lblName = new Label
            {
                Text = "Nama Pemain:",
                Font = new Font("Consolas", 12, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(50, 90),
                BackColor = Color.Transparent
            };

            // TextBox untuk input nama
            txtPlayerName = new TextBox
            {
                Font = new Font("Consolas", 12),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(20, 30, 50),
                Location = new Point(50, 120),
                Size = new Size(300, 35),
                Text = "PLAYER",
                BorderStyle = BorderStyle.FixedSingle
            };

            // Tombol Submit
            btnSubmit = new Button
            {
                Text = "SUBMIT",
                Font = new Font("Consolas", 12, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(20, 30, 50),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(140, 40),
                Location = new Point(80, 180),
                Cursor = Cursors.Hand
            };
            btnSubmit.FlatAppearance.BorderColor = Color.FromArgb(102, 255, 178);
            btnSubmit.FlatAppearance.BorderSize = 2;
            btnSubmit.Click += (s, e) => SubmitName();

            btnSubmit.MouseEnter += (s, e) =>
            {
                btnSubmit.BackColor = Color.FromArgb(102, 255, 178);
                btnSubmit.ForeColor = Color.Black;
            };

            btnSubmit.MouseLeave += (s, e) =>
            {
                btnSubmit.BackColor = Color.FromArgb(20, 30, 50);
                btnSubmit.ForeColor = Color.White;
            };

            // Tombol Cancel
            btnCancel = new Button
            {
                Text = "CANCEL",
                Font = new Font("Consolas", 12, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(20, 30, 50),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(140, 40),
                Location = new Point(230, 180),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(92, 196, 255);
            btnCancel.FlatAppearance.BorderSize = 2;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            btnCancel.MouseEnter += (s, e) =>
            {
                btnCancel.BackColor = Color.FromArgb(92, 196, 255);
                btnCancel.ForeColor = Color.Black;
            };

            btnCancel.MouseLeave += (s, e) =>
            {
                btnCancel.BackColor = Color.FromArgb(20, 30, 50);
                btnCancel.ForeColor = Color.White;
            };

            this.Controls.Add(lblScore);
            this.Controls.Add(lblName);
            this.Controls.Add(txtPlayerName);
            this.Controls.Add(btnSubmit);
            this.Controls.Add(btnCancel);

            this.Paint += (s, e) =>
            {
                using (Pen neonPen = new Pen(Color.FromArgb(255, 214, 102), 2))
                {
                    e.Graphics.DrawRectangle(neonPen, 10, 10, this.ClientSize.Width - 20, this.ClientSize.Height - 20);
                }
            };
        }

        private void SubmitName()
        {
            if (!string.IsNullOrWhiteSpace(txtPlayerName.Text))
            {
                PlayerName = txtPlayerName.Text.ToUpper();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Masukkan nama pemain!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
