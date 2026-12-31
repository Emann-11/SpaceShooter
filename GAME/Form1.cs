using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GAME
{
    public partial class Form1 : Form
    {
        // Lists to track active projectile and hazard controls in memory
        private List<PictureBox> playerFires = new List<PictureBox>();
        private List<PictureBox> enemyFires = new List<PictureBox>();
        private List<PictureBox> meteorList = new List<PictureBox>();

        private bool canShoot = true;
        private Random rand = new Random();

        // Scoring metric configuration
        private int score = 0;
        private Label lblScore; // REQUIRED BY MANUAL

        // Enemy references
        private PictureBox enemyBlack;
        private PictureBox enemyBlue;

        // Track states for enemy live metrics
        private bool isBlackLive = true;
        private bool isBlueLive = true;

        // Track directions for enemy automated movement patrols
        private string enemyBlackDirection = "MovingRight";
        private string enemyBlueDirection = "MovingLeft";

        // Timing intervals and counters to manage enemy automatic fire rates
        private int enemyBlackLastTimeToFire = 0;
        private int enemyBlueLastTimeToFire = 0;
        private int enemyBlackTimeToFire = 30;
        private int enemyBlueTimeToFire = 45;

        // Timing variables to handle automatic random meteor generation intervals
        private int lastMeteorGenerationTime = 0;
        private int meteorGenerationTime = 40;

        // Player ship physics flags
        private bool goLeft = false;
        private bool goRight = false;
        private int playerSpeed = 8;

        public Form1()
        {
            InitializeComponent();

            // Explicitly route peripheral inputs down to form hooks
            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(Form1_KeyDown);
            this.KeyUp += new KeyEventHandler(Form1_KeyUp);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.DoubleBuffered = true;
            this.BackColor = Color.Black;

            // Initialize UI elements and start loop
            InitializeGameInterface();
        }

        private void InitializeGameInterface()
        {
            // --- TEMPORARY VISUALS FOR ENEMIES IF RESOURCE IMAGES ARE ABSENT ---
            Bitmap mockBlackImg = new Bitmap(35, 35);
            using (Graphics g = Graphics.FromImage(mockBlackImg)) g.Clear(Color.Purple);

            Bitmap mockBlueImg = new Bitmap(35, 35);
            using (Graphics g = Graphics.FromImage(mockBlueImg)) g.Clear(Color.DeepSkyBlue);
            // ------------------------------------------------------------------

            // Generate enemy objects dynamically via factory method
            enemyBlack = createEnemy(mockBlackImg);
            enemyBlue = createEnemy(mockBlueImg);

            // Add generated enemies to the UI display stack
            this.Controls.Add(enemyBlack);
            this.Controls.Add(enemyBlue);
            enemyBlack.BringToFront();
            enemyBlue.BringToFront();

            // Setup Score HUD elements programmatically
            lblScore = new Label();
            lblScore.Text = "Score: " + score.ToString();
            lblScore.ForeColor = Color.White;
            lblScore.BackColor = Color.Transparent;
            lblScore.Font = new Font("Arial", 12, FontStyle.Bold);
            lblScore.Location = new Point(10, 10);
            lblScore.AutoSize = true;
            this.Controls.Add(lblScore);
            lblScore.BringToFront();

            gametimer.Start();
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            // 1. Handle user-driven player spaceship translation
            if (goLeft == true && player.Left > 0)
            {
                player.Left -= playerSpeed;
            }
            if (goRight == true && player.Left + player.Width < this.ClientSize.Width)
            {
                player.Left += playerSpeed;
            }

            // 2. Animate player projectiles upward
            for (int i = 0; i < playerFires.Count; i++)
            {
                playerFires[i].Top -= 20;
            }

            // 3. REMOVING UNNECESSARY BULLETS FROM THE MEMORY
            for (int idx = playerFires.Count - 1; idx >= 0; idx--)
            {
                if (playerFires[idx].Bottom < 0)
                {
                    this.Controls.Remove(playerFires[idx]);
                    playerFires.RemoveAt(idx);
                }
            }

            // 4. Update horizontal movement tracks for patrol enemies safely
            if (isBlackLive && enemyBlack != null)
            {
                moveEnemy(enemyBlack, ref enemyBlackDirection);
            }
            if (isBlueLive && enemyBlue != null)
            {
                moveEnemy(enemyBlue, ref enemyBlueDirection);
            }

            // Temporary block placeholder image for enemy lasers
            Bitmap mockEnemyLaser = new Bitmap(6, 16);
            using (Graphics g = Graphics.FromImage(mockEnemyLaser)) g.Clear(Color.LimeGreen);

            // Progress countdown tracking clocks
            enemyBlackLastTimeToFire++;
            enemyBlueLastTimeToFire++;

            // Trigger automatic laser fire for Black Enemy
            if (isBlackLive && enemyBlack != null && enemyBlackLastTimeToFire >= enemyBlackTimeToFire)
            {
                PictureBox pbFire = createFire(mockEnemyLaser, enemyBlack);
                enemyFires.Add(pbFire);
                this.Controls.Add(pbFire);
                pbFire.BringToFront();
                enemyBlackLastTimeToFire = 0;
            }

            // Trigger automatic laser fire for Blue Enemy
            if (isBlueLive && enemyBlue != null && enemyBlueLastTimeToFire >= enemyBlueTimeToFire)
            {
                PictureBox pbFire = createFire(mockEnemyLaser, enemyBlue);
                enemyFires.Add(pbFire);
                this.Controls.Add(pbFire);
                pbFire.BringToFront();
                enemyBlueLastTimeToFire = 0;
            }

            // Project all active enemy fires downward across the screen
            foreach (PictureBox bullet in enemyFires)
            {
                bullet.Top = bullet.Top + 15;
            }

            // Memory Management loop for stray enemy lasers
            for (int idx = enemyFires.Count - 1; idx >= 0; idx--)
            {
                if (enemyFires[idx].Top > this.Height)
                {
                    this.Controls.Remove(enemyFires[idx]);
                    enemyFires.RemoveAt(idx);
                }
            }

            // RANDOM GENERATION AND MOVEMENT: METEOROIDS
            lastMeteorGenerationTime++;
            if (lastMeteorGenerationTime >= meteorGenerationTime)
            {
                Bitmap mockMeteorImg = new Bitmap(35, 35);
                using (Graphics g = Graphics.FromImage(mockMeteorImg)) g.Clear(Color.SaddleBrown);

                PictureBox pbMeteor = createMeteor(mockMeteorImg);
                meteorList.Add(pbMeteor);
                this.Controls.Add(pbMeteor);
                pbMeteor.BringToFront();

                lastMeteorGenerationTime = 0;
            }

            // Move meteoroids down across the interface window
            foreach (PictureBox meteor in meteorList)
            {
                meteor.Top += 5;
            }

            // Memory cleanup loop for missed space hazards
            for (int idx = meteorList.Count - 1; idx >= 0; idx--)
            {
                if (meteorList[idx].Top > this.Height)
                {
                    this.Controls.Remove(meteorList[idx]);
                    meteorList.RemoveAt(idx);
                }
            }

            // Update Progress Bar tracking visual position anchor beneath ship layout
            if (pbPlayerHealth != null)
            {
                pbPlayerHealth.Left = player.Left;
                pbPlayerHealth.Top = player.Bottom + 5;
                pbPlayerHealth.Width = player.Width;
            }

            // COLLISION RESOLUTION: ENEMY LASERS HITTING PLAYER
            for (int i = enemyFires.Count - 1; i >= 0; i--)
            {
                if (enemyFires[i].Bounds.IntersectsWith(player.Bounds))
                {
                    if (pbPlayerHealth != null && pbPlayerHealth.Value > 0)
                    {
                        if (pbPlayerHealth.Value >= 10)
                        {
                            pbPlayerHealth.Value -= 10;
                        }
                        else
                        {
                            pbPlayerHealth.Value = 0;
                        }
                    }

                    this.Controls.Remove(enemyFires[i]);
                    enemyFires.RemoveAt(i);

                    if (pbPlayerHealth != null && pbPlayerHealth.Value <= 0)
                    {
                        // Generate RED bitmap box for Game Over requirement
                        Bitmap mockOver = new Bitmap(150, 50);
                        using (Graphics g = Graphics.FromImage(mockOver)) { g.Clear(Color.Red); }

                        TriggerGameEndSequence(mockOver);
                        return;
                    }
                }
            }

            // COLLISION RESOLUTION: PLAYER LASERS DESTROYING ENEMY & HAZARDS
            for (int pIdx = playerFires.Count - 1; pIdx >= 0; pIdx--)
            {
                PictureBox pBullet = playerFires[pIdx];
                bool removeBullet = false;

                // Part A: Check hits against Meteor Hazard Objects
                for (int mIdx = meteorList.Count - 1; mIdx >= 0; mIdx--)
                {
                    if (pBullet.Bounds.IntersectsWith(meteorList[mIdx].Bounds))
                    {
                        score += 5;
                        lblScore.Text = "Score: " + score.ToString(); // Update Live HUD Label

                        this.Controls.Remove(meteorList[mIdx]);
                        meteorList.RemoveAt(mIdx);

                        removeBullet = true;
                        break;
                    }
                }

                // If bullet hit a meteor, delete it and move to the next projectile
                if (removeBullet)
                {
                    this.Controls.Remove(pBullet);
                    playerFires.RemoveAt(pIdx);
                    continue;
                }

                // Part B: Check hits against Enemy Fleet Formations (Modified to hide instead of crash delete)
                if (isBlackLive && enemyBlack != null && pBullet.Bounds.IntersectsWith(enemyBlack.Bounds))
                {
                    score += 10;
                    lblScore.Text = "Score: " + score.ToString();

                    this.Controls.Remove(pBullet);
                    playerFires.RemoveAt(pIdx);

                    enemyBlack.Hide(); // Flag Visibility Hidden
                    isBlackLive = false;
                    continue;
                }

                if (isBlueLive && enemyBlue != null && pBullet.Bounds.IntersectsWith(enemyBlue.Bounds))
                {
                    score += 15;
                    lblScore.Text = "Score: " + score.ToString();

                    this.Controls.Remove(pBullet);
                    playerFires.RemoveAt(pIdx);

                    enemyBlue.Hide(); // Flag Visibility Hidden
                    isBlueLive = false;
                    continue;
                }
            }

            // GAME WIN CONDITION VERIFICATION
            if (isBlackLive == false && isBlueLive == false)
            {
                // Generate GREEN bitmap box for Victory requirement
                Bitmap mockWin = new Bitmap(150, 50);
                using (Graphics g = Graphics.FromImage(mockWin)) { g.Clear(Color.Green); }

                TriggerGameEndSequence(mockWin);
            }
        }

        // Reusable structural function to create projectiles
        private PictureBox createFire(Image fireImage, PictureBox source)
        {
            PictureBox pbFire = new PictureBox();
            pbFire.Image = fireImage;
            pbFire.Width = fireImage.Width;
            pbFire.Height = fireImage.Height;
            pbFire.BackColor = Color.Transparent;
            pbFire.SizeMode = PictureBoxSizeMode.AutoSize;

            int fireX = source.Left + (source.Width / 2) - (pbFire.Width / 2);
            int fireY = source.Top + source.Height;

            if (source == player)
            {
                fireY = source.Top - pbFire.Height;
            }

            pbFire.Location = new Point(fireX, fireY);
            return pbFire;
        }

        private void MakeBullet()
        {
            Bitmap playerLaserImg = new Bitmap(6, 18);
            using (Graphics g = Graphics.FromImage(playerLaserImg)) g.Clear(Color.OrangeRed);

            PictureBox pbFire = createFire(playerLaserImg, player);

            playerFires.Add(pbFire);
            this.Controls.Add(pbFire);
            pbFire.BringToFront();
        }

        private PictureBox createEnemy(Image img)
        {
            PictureBox pbEnemy = new PictureBox();

            int left = rand.Next(30, this.Width - 50);
            int top = rand.Next(5, img.Height + 20);

            pbEnemy.Left = left;
            pbEnemy.Top = top;
            pbEnemy.Height = img.Height;
            pbEnemy.Width = img.Width;
            pbEnemy.BackColor = Color.Transparent;
            pbEnemy.Image = img;
            pbEnemy.SizeMode = PictureBoxSizeMode.Zoom;

            return pbEnemy;
        }

        private PictureBox createMeteor(Image img)
        {
            PictureBox pbMeteor = new PictureBox();

            int left = rand.Next(20, this.Width - 60);
            int top = -img.Height;

            pbMeteor.Left = left;
            pbMeteor.Top = top;
            pbMeteor.Height = img.Height;
            pbMeteor.Width = img.Width;
            pbMeteor.BackColor = Color.Transparent;
            pbMeteor.Image = img;
            pbMeteor.SizeMode = PictureBoxSizeMode.Zoom;

            return pbMeteor;
        }

        private void moveEnemy(PictureBox enemy, ref string enemyDirection)
        {
            if (enemyDirection == "MovingRight")
            {
                enemy.Left = enemy.Left + 10;
            }
            if (enemyDirection == "MovingLeft")
            {
                enemy.Left = enemy.Left - 10;
            }

            if ((enemy.Left + enemy.Width) > this.Width)
            {
                enemyDirection = "MovingLeft";
            }
            if (enemy.Left <= 2)
            {
                enemyDirection = "MovingRight";
            }
        }

        // Compliant End Game System Hooking into Lab 12 custom Form
        private void TriggerGameEndSequence(Image endStateVisual)
        {
            gametimer.Stop();

            // Open the custom required sub-form window modal layer instead of plain text boxes
            frmGameEnd gameEndingDialog = new frmGameEnd(endStateVisual);
            DialogResult dialogResolution = gameEndingDialog.ShowDialog();

            if (dialogResolution == DialogResult.Yes)
            {
                this.Close(); // Exit Action
            }
            else if (dialogResolution == DialogResult.No)
            {
                RestartGame(); // Restart Action
            }
        }

        private void RestartGame()
        {
            score = 0;
            this.Controls.Clear();

            // Wipe collections 
            playerFires.Clear();
            enemyFires.Clear();
            meteorList.Clear();

            // Re-establish tracking states
            isBlackLive = true;
            isBlueLive = true;
            enemyBlackDirection = "MovingRight";
            enemyBlueDirection = "MovingLeft";
            enemyBlackLastTimeToFire = 0;
            enemyBlueLastTimeToFire = 0;
            lastMeteorGenerationTime = 0;

            // Re-inject core player elements back onto base form container 
            this.Controls.Add(player);
            if (pbPlayerHealth != null)
            {
                pbPlayerHealth.Value = 100;
                this.Controls.Add(pbPlayerHealth);
            }

            // Restore engine layout completely
            InitializeGameInterface();
            player.Left = (this.ClientSize.Width / 2) - (player.Width / 2);
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left) { goLeft = true; }
            if (e.KeyCode == Keys.Right) { goRight = true; }

            if (e.KeyCode == Keys.Space && canShoot == true)
            {
                MakeBullet();
                canShoot = false;
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left) { goLeft = false; }
            if (e.KeyCode == Keys.Right) { goRight = false; }

            if (e.KeyCode == Keys.Space)
            {
                canShoot = true;
            }
        }
    }
}