using System;
using System.Drawing;
using System.Windows.Forms;

namespace Flappy_Bird
{
    public partial class Form1 : Form
    {
        int pipeSpeed = 8;
        int gravity = 2;
        int velocity = 0;
        int score = 0;
        Random rand = new Random();

        bool isGameOver = false;
        bool gameStarted = false;

        public Form1()
        {
            InitializeComponent();
            scoreText.Parent = this;
            scoreText.BackColor = Color.Transparent;

            pipeTop.SizeMode = pipeDown.SizeMode = PictureBoxSizeMode.StretchImage;
            pipeTop2.SizeMode = pipeDown2.SizeMode = PictureBoxSizeMode.StretchImage;

            ResetGame();
        }

        private void ResetGame()
        {
            gameTimer.Stop();
            score = 0;
            velocity = 0;
            scoreText.Text = "0";
            isGameOver = false;
            gameStarted = false;

            flappyBird.Top = 150;
            flappyBird.Visible = false;

            pipeTop.Left = 600;
            pipeDown.Left = 600;

            pipeTop2.Left = 950;
            pipeDown2.Left = 950;

            SetPipeHeight(pipeTop, pipeDown);
            SetPipeHeight(pipeTop2, pipeDown2);

            picStart.Visible = true;
            picGameOver.Visible = false;
            scoreText.BringToFront();
            picStart.BringToFront();
            flappyBird.BringToFront();
        }

        private void SetPipeHeight(PictureBox top, PictureBox bottom)
        {
            int gap = 150;
            int topHeight = rand.Next(50, 250);
            top.Top = 0;
            top.Height = topHeight;
            bottom.Top = topHeight + gap;
            bottom.Height = 505 - bottom.Top; 
        }

        private void gameTimerEvent(object sender, EventArgs e)
        {
            velocity += gravity;
            flappyBird.Top += velocity;

            pipeTop.Left -= pipeSpeed;
            pipeDown.Left -= pipeSpeed;
            pipeTop2.Left -= pipeSpeed;
            pipeDown2.Left -= pipeSpeed;

            scoreText.Text = score.ToString();

            if (pipeDown.Left < -100)
            {
                pipeTop.Left = 600;
                pipeDown.Left = 600;
                SetPipeHeight(pipeTop, pipeDown);
                score++;
            }

            if (pipeDown2.Left < -100)
            {
                pipeTop2.Left = 600;
                pipeDown2.Left = 600;
                SetPipeHeight(pipeTop2, pipeDown2);
                score++;
            }

            if (flappyBird.Bounds.IntersectsWith(pipeDown.Bounds) ||
                flappyBird.Bounds.IntersectsWith(pipeTop.Bounds) ||
                flappyBird.Bounds.IntersectsWith(pipeDown2.Bounds) ||
                flappyBird.Bounds.IntersectsWith(pipeTop2.Bounds) ||
                flappyBird.Bounds.IntersectsWith(ground.Bounds) ||
                flappyBird.Top < -50)
            {
                EndGame();
            }
        }

        private void keyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                if (!gameStarted && !isGameOver)
                {
                    gameStarted = true;
                    picStart.Visible = false;
                    flappyBird.Visible = true;
                    gameTimer.Start();
                }

                if (isGameOver)
                {
                    ResetGame();
                }
                else
                {
                    velocity = -15;
                }
            }
        }

        private void EndGame()
        {
            gameTimer.Stop();
            isGameOver = true;
            picGameOver.Visible = true;
            picGameOver.BringToFront();
        }
    }
}