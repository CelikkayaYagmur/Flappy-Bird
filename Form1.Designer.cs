namespace Flappy_Bird
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            flappyBird = new PictureBox();
            pipeTop = new PictureBox();
            ground = new PictureBox();
            pipeDown = new PictureBox();
            gameTimer = new System.Windows.Forms.Timer(components);
            picGameOver = new PictureBox();
            picStart = new PictureBox();
            scoreText = new Label();
            pipeDown2 = new PictureBox();
            pipeTop2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)flappyBird).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pipeTop).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ground).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pipeDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picGameOver).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picStart).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pipeDown2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pipeTop2).BeginInit();
            SuspendLayout();
            // 
            // flappyBird
            // 
            flappyBird.BackColor = Color.Transparent;
            flappyBird.Image = Properties.Resources.yellowbird_midflap;
            flappyBird.Location = new Point(217, 311);
            flappyBird.Name = "flappyBird";
            flappyBird.Size = new Size(68, 52);
            flappyBird.SizeMode = PictureBoxSizeMode.StretchImage;
            flappyBird.TabIndex = 0;
            flappyBird.TabStop = false;
            // 
            // pipeTop
            // 
            pipeTop.BackColor = Color.Transparent;
            pipeTop.Image = Properties.Resources.pipe_green_top;
            pipeTop.Location = new Point(274, -2);
            pipeTop.Name = "pipeTop";
            pipeTop.Size = new Size(71, 184);
            pipeTop.SizeMode = PictureBoxSizeMode.StretchImage;
            pipeTop.TabIndex = 1;
            pipeTop.TabStop = false;
            // 
            // ground
            // 
            ground.BackColor = Color.Transparent;
            ground.Image = Properties.Resources._base;
            ground.Location = new Point(-6, 505);
            ground.Name = "ground";
            ground.Size = new Size(514, 158);
            ground.SizeMode = PictureBoxSizeMode.StretchImage;
            ground.TabIndex = 2;
            ground.TabStop = false;
            // 
            // pipeDown
            // 
            pipeDown.BackColor = Color.Transparent;
            pipeDown.Image = Properties.Resources.pipe_green;
            pipeDown.Location = new Point(243, 363);
            pipeDown.Name = "pipeDown";
            pipeDown.Size = new Size(71, 143);
            pipeDown.SizeMode = PictureBoxSizeMode.StretchImage;
            pipeDown.TabIndex = 3;
            pipeDown.TabStop = false;
            // 
            // gameTimer
            // 
            gameTimer.Enabled = true;
            gameTimer.Interval = 20;
            gameTimer.Tick += gameTimerEvent;
            // 
            // picGameOver
            // 
            picGameOver.BackColor = Color.Transparent;
            picGameOver.Image = Properties.Resources.gameover;
            picGameOver.Location = new Point(73, 216);
            picGameOver.Name = "picGameOver";
            picGameOver.Size = new Size(348, 89);
            picGameOver.SizeMode = PictureBoxSizeMode.StretchImage;
            picGameOver.TabIndex = 5;
            picGameOver.TabStop = false;
            picGameOver.Visible = false;
            // 
            // picStart
            // 
            picStart.BackColor = Color.Transparent;
            picStart.Image = Properties.Resources.message;
            picStart.Location = new Point(73, -2);
            picStart.Name = "picStart";
            picStart.Size = new Size(348, 506);
            picStart.SizeMode = PictureBoxSizeMode.StretchImage;
            picStart.TabIndex = 6;
            picStart.TabStop = false;
            // 
            // scoreText
            // 
            scoreText.AutoSize = true;
            scoreText.BackColor = Color.Transparent;
            scoreText.Font = new Font("Segoe UI", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            scoreText.Location = new Point(12, 9);
            scoreText.Name = "scoreText";
            scoreText.Size = new Size(0, 62);
            scoreText.TabIndex = 7;
            // 
            // pipeDown2
            // 
            pipeDown2.BackColor = Color.Transparent;
            pipeDown2.Image = Properties.Resources.pipe_green;
            pipeDown2.Location = new Point(437, 400);
            pipeDown2.Name = "pipeDown2";
            pipeDown2.Size = new Size(71, 106);
            pipeDown2.SizeMode = PictureBoxSizeMode.StretchImage;
            pipeDown2.TabIndex = 8;
            pipeDown2.TabStop = false;
            // 
            // pipeTop2
            // 
            pipeTop2.BackColor = Color.Transparent;
            pipeTop2.Image = Properties.Resources.pipe_green_top;
            pipeTop2.Location = new Point(437, -2);
            pipeTop2.Name = "pipeTop2";
            pipeTop2.Size = new Size(71, 266);
            pipeTop2.SizeMode = PictureBoxSizeMode.StretchImage;
            pipeTop2.TabIndex = 9;
            pipeTop2.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.background_day;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(502, 653);
            Controls.Add(pipeTop2);
            Controls.Add(pipeDown2);
            Controls.Add(scoreText);
            Controls.Add(picStart);
            Controls.Add(picGameOver);
            Controls.Add(pipeDown);
            Controls.Add(ground);
            Controls.Add(pipeTop);
            Controls.Add(flappyBird);
            DoubleBuffered = true;
            Name = "Form1";
            Text = "Flappy Bird Game";
            KeyDown += keyDown;
            ((System.ComponentModel.ISupportInitialize)flappyBird).EndInit();
            ((System.ComponentModel.ISupportInitialize)pipeTop).EndInit();
            ((System.ComponentModel.ISupportInitialize)ground).EndInit();
            ((System.ComponentModel.ISupportInitialize)pipeDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)picGameOver).EndInit();
            ((System.ComponentModel.ISupportInitialize)picStart).EndInit();
            ((System.ComponentModel.ISupportInitialize)pipeDown2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pipeTop2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox flappyBird;
        private PictureBox pipeTop;
        private PictureBox ground;
        private PictureBox pipeDown;
        private System.Windows.Forms.Timer gameTimer;
        private PictureBox picGameOver;
        private PictureBox picStart;
        private Label scoreText;
        private PictureBox pipeDown2;
        private PictureBox pipeTop2;
    }
}
