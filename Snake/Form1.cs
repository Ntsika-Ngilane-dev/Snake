using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Snake
{
    public partial class Form1 : Form
    {
        private Timer gameTimer;
        private List<Point> snake;
        private Point food;
        private int direction; // 0=up, 1=right, 2=down, 3=left
        private int score;
        private int gridSize = 20;
        private int gridWidth = 30;
        private int gridHeight = 20;
        private bool gameOver;
        private Random rand = new Random();

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.ClientSize = new Size(gridWidth * gridSize, gridHeight * gridSize + 40);
            this.Text = "Professional Snake Game";
            StartGame();

            gameTimer = new Timer();
            gameTimer.Interval = 60;
            gameTimer.Tick += GameTick;
            gameTimer.Start();

            this.KeyDown += Form1_KeyDown;
        }

        private void StartGame()
        {
            snake = new List<Point> { new Point(gridWidth / 2, gridHeight / 2) };
            direction = 1;
            score = 0;
            gameOver = false;
            PlaceFood();
        }

        private void PlaceFood()
        {
            do
            {
                food = new Point(rand.Next(gridWidth), rand.Next(gridHeight));
            } while (snake.Contains(food));
        }

        private void GameTick(object sender, EventArgs e)
        {
            if (gameOver) return;

            Point head = snake[0];
            Point newHead = head;
            switch (direction)
            {
                case 0: newHead.Y -= 1; break;
                case 1: newHead.X += 1; break;
                case 2: newHead.Y += 1; break;
                case 3: newHead.X -= 1; break;
            }

            // Check collision
            if (newHead.X < 0 || newHead.X >= gridWidth || newHead.Y < 0 || newHead.Y >= gridHeight || snake.Contains(newHead))
            {
                gameOver = true;
                gameTimer.Stop();
                Invalidate();
                return;
            }

            snake.Insert(0, newHead);

            if (newHead == food)
            {
                score += 10;
                PlaceFood();
            }
            else
            {
                snake.RemoveAt(snake.Count - 1);
            }

            Invalidate();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (gameOver && e.KeyCode == Keys.Space)
            {
                StartGame();
                gameTimer.Start();
                Invalidate();
                return;
            }

            if (e.KeyCode == Keys.Up && direction != 2) direction = 0;
            else if (e.KeyCode == Keys.Right && direction != 3) direction = 1;
            else if (e.KeyCode == Keys.Down && direction != 0) direction = 2;
            else if (e.KeyCode == Keys.Left && direction != 1) direction = 3;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            // Draw background
            g.Clear(Color.FromArgb(102, 126, 234));

            // Draw snake
            for (int i = 0; i < snake.Count; i++)
            {
                Brush b = i == 0 ? Brushes.LimeGreen : Brushes.Green;
                g.FillRectangle(b, snake[i].X * gridSize, snake[i].Y * gridSize, gridSize, gridSize);
            }

            // Draw food
            g.FillEllipse(Brushes.Red, food.X * gridSize, food.Y * gridSize, gridSize, gridSize);

            // Draw score
            g.DrawString($"Score: {score}", new Font("Arial", 16, FontStyle.Bold), Brushes.White, 10, gridHeight * gridSize + 5);

            // Draw game over
            if (gameOver)
            {
                string msg = "GAME OVER! Press SPACE to restart";
                SizeF sz = g.MeasureString(msg, this.Font);
                g.DrawString(msg, this.Font, Brushes.White, (ClientSize.Width - sz.Width) / 2, (ClientSize.Height - sz.Height) / 2);
            }
        }
    }
}
