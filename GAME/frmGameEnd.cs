using System;
using System.Drawing;
using System.Windows.Forms;

namespace GAME
{
    // Added the 'partial' keyword back to perfectly align with your background designer file
    public partial class frmGameEnd : Form
    {
        private PictureBox pbDisplay;
        private Button btnRestart;
        private Button btnExit;

        // Custom constructor accepting the game-state snapshot
        public frmGameEnd(Image backgroundScreen)
        {
            // Call the auto-generated initialization routine required by the background designer file
            InitializeComponent();

            // Set up pop-up window styling metrics directly in code
            this.Size = new Size(480, 320);
            this.FormBorderStyle = FormBorderStyle.FixedDialog; // Gives it a clean border dialog layout
            this.StartPosition = FormStartPosition.CenterParent; // FIXED: Typo resolved cleanly
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ControlBox = false;
            this.BackColor = Color.Black;

            // 1. Setup Status Image Display Container
            pbDisplay = new PictureBox();
            pbDisplay.Size = new Size(300, 128);
            pbDisplay.Location = new Point(85, 30);
            pbDisplay.SizeMode = PictureBoxSizeMode.Zoom;
            pbDisplay.Image = backgroundScreen;
            this.Controls.Add(pbDisplay);

            // 2. Setup Play Action Trigger Interfaces
            btnRestart = new Button();
            btnRestart.Text = "Play Again";
            btnRestart.Size = new Size(120, 40);
            btnRestart.Location = new Point(90, 180);
            btnRestart.ForeColor = Color.White;
            btnRestart.BackColor = Color.FromArgb(50, 50, 50);
            btnRestart.Font = new Font("Arial", 10, FontStyle.Bold);
            btnRestart.Click += new EventHandler(cmdRestart_Click);
            this.Controls.Add(btnRestart);

            btnExit = new Button();
            btnExit.Text = "Exit Game";
            btnExit.Size = new Size(120, 40);
            btnExit.Location = new Point(250, 180);
            btnExit.ForeColor = Color.White;
            btnExit.BackColor = Color.FromArgb(50, 50, 50);
            btnExit.Font = new Font("Arial", 10, FontStyle.Bold);
            btnExit.Click += new EventHandler(cmdExit_Click);
            this.Controls.Add(btnExit);
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Yes; // Signals Form1 to Close down
            this.Close();
        }

        private void cmdRestart_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.No;  // Signals Form1 to trigger Restart() loop
            this.Close();
        }
    }
}