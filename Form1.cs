using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using FlappyBirdRemedial.Models;
using FlappyBirdRemedial.Managers;

namespace FlappyBirdRemedial
{
    public partial class Form1 : Form
    {
        private GameManager gameManager;
        private System.Windows.Forms.Timer gameTimer;
        private bool isPaused = false;

        public Form1()
        {
            InitializeComponent();

            Text = "Flappy Bird - Remedial PBO";
            ClientSize = new Size(500, 600);
            MinimumSize = new Size(400, 450);
            StartPosition = FormStartPosition.CenterScreen;

            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;

            DoubleBuffered = true;
            KeyPreview = true;

            gameManager = new GameManager();

            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 30;
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();

            KeyDown += Form1_KeyDown;
        }

        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            if (isPaused || gameManager.GameOver)
                return;

            gameManager.Perbarui();

            if (gameManager.GameOver)
            {
                gameTimer.Stop();
            }

            Invalidate();
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            // Pause dan Resume menggunakan tombol P
            if (e.KeyCode == Keys.P)
            {
                if (!gameManager.GameOver)
                {
                    isPaused = !isPaused;

                    if (isPaused)
                    {
                        gameTimer.Stop();
                    }
                    else
                    {
                        gameTimer.Start();
                    }

                    Invalidate();
                }

                return;
            }

            // SPACE untuk terbang atau restart
            if (e.KeyCode == Keys.Space)
            {
                if (gameManager.GameOver)
                {
                    gameManager.MulaiUlang();
                    isPaused = false;
                    gameTimer.Start();
                }

                if (!isPaused)
                {
                    gameManager.Burung.Terbang();
                }

                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;

            g.Clear(Color.SkyBlue);

            // Menyesuaikan ukuran permainan dengan jendela
            float skalaX = ClientSize.Width / 500f;
            float skalaY = ClientSize.Height / 600f;
            float skala = Math.Min(skalaX, skalaY);

            float offsetX =
                (ClientSize.Width - 500 * skala) / 2f;

            float offsetY =
                (ClientSize.Height - 600 * skala) / 2f;

            g.Transform = new Matrix(
                skala,
                0,
                0,
                skala,
                offsetX,
                offsetY
            );

            // Menggambar objek permainan
            foreach (ObjekGame item in gameManager.Objek)
            {
                if (item is Burung)
                {
                    // Badan burung
                    g.FillEllipse(
                        Brushes.Yellow,
                        item.X,
                        item.Y,
                        35,
                        30
                    );

                    // Mata burung
                    g.FillEllipse(
                        Brushes.Black,
                        item.X + 23,
                        item.Y + 5,
                        5,
                        5
                    );
                }
                else if (item is Pipa)
                {
                    Pipa pipa = (Pipa)item;

                    int tinggiAtas =
                        pipa.Y - pipa.TinggiCelah / 2;

                    int posisiBawah =
                        pipa.Y + pipa.TinggiCelah / 2;

                    // Pipa atas
                    g.FillRectangle(
                        Brushes.Green,
                        pipa.X,
                        0,
                        65,
                        tinggiAtas
                    );

                    // Pipa bawah
                    g.FillRectangle(
                        Brushes.Green,
                        pipa.X,
                        posisiBawah,
                        65,
                        560 - posisiBawah
                    );
                }
                else if (item is Koin)
                {
                    Koin koin = (Koin)item;

                    if (!koin.SudahDiambil)
                    {
                        g.FillEllipse(
                            Brushes.Gold,
                            koin.X,
                            koin.Y,
                            25,
                            25
                        );
                    }
                }
            }

            // Menggambar tanah
            g.FillRectangle(
                Brushes.SaddleBrown,
                0,
                560,
                500,
                40
            );

            g.ResetTransform();

            // Font tampilan
            using (Font judul = new Font(
                "Arial", 22, FontStyle.Bold))
            using (Font skorFont = new Font(
                "Arial", 16, FontStyle.Bold))
            using (Font instruksiFont = new Font(
                "Arial", 12, FontStyle.Bold))
            {
                // Judul permainan
                DrawCenteredText(
                    g,
                    "FLAPPY BIRD",
                    judul,
                    Brushes.White,
                    ClientSize.Width / 2f,
                    20
                );

                // Skor saat ini
                g.DrawString(
                    "SKOR: " + gameManager.Skor,
                    skorFont,
                    Brushes.White,
                    20,
                    65
                );

                // High Score
                g.DrawString(
                    "HIGH SCORE: " + gameManager.HighScore,
                    skorFont,
                    Brushes.Gold,
                    20,
                    95
                );

                // Tampilan Game Over
                if (gameManager.GameOver)
                {
                    float tengahY =
                        ClientSize.Height / 2f;

                    using (Font gameOverFont = new Font(
                        "Arial", 30, FontStyle.Bold))
                    {
                        DrawCenteredText(
                            g,
                            "GAME OVER",
                            gameOverFont,
                            Brushes.Red,
                            ClientSize.Width / 2f,
                            tengahY - 55
                        );
                    }

                    DrawCenteredText(
                        g,
                        "Tekan SPACE untuk bermain lagi",
                        instruksiFont,
                        Brushes.White,
                        ClientSize.Width / 2f,
                        tengahY + 20
                    );
                }
                // Tampilan Pause
                else if (isPaused)
                {
                    float tengahY =
                        ClientSize.Height / 2f;

                    using (Font pauseFont = new Font(
                        "Arial", 36, FontStyle.Bold))
                    {
                        DrawCenteredText(
                            g,
                            "PAUSED",
                            pauseFont,
                            Brushes.Orange,
                            ClientSize.Width / 2f,
                            tengahY - 50
                        );
                    }

                    DrawCenteredText(
                        g,
                        "Tekan P untuk melanjutkan",
                        instruksiFont,
                        Brushes.White,
                        ClientSize.Width / 2f,
                        tengahY + 15
                    );
                }
                else
                {
                    // Instruksi bermain
                    DrawCenteredText(
                        g,
                        "SPACE = TERBANG | P = PAUSE",
                        instruksiFont,
                        Brushes.White,
                        ClientSize.Width / 2f,
                        130
                    );
                }
            }
        }

        // Method untuk menampilkan teks di tengah
        private void DrawCenteredText(
            Graphics g,
            string text,
            Font font,
            Brush brush,
            float centerX,
            float y)
        {
            SizeF ukuran = g.MeasureString(text, font);

            g.DrawString(
                text,
                font,
                brush,
                centerX - ukuran.Width / 2f,
                y
            );
        }
    }
}
