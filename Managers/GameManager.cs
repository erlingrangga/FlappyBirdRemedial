using System;
using System.Collections.Generic;
using System.Drawing;
using FlappyBirdRemedial.Models;

namespace FlappyBirdRemedial.Managers
{
    public class GameManager
    {
        private List<ObjekGame> objek;
        private Pipa pipa = null!;
        private Koin koin = null!;
        private Random random;

        private int skor;
        private bool gameOver;

        private HighScoreManager highScoreManager;
        private int highScore;

        public Burung Burung { get; private set; } = null!;

        public int Skor
        {
            get { return skor; }
        }

        public int HighScore
        {
            get { return highScore; }
        }

        public bool GameOver
        {
            get { return gameOver; }
        }

        public GameManager()
        {
            random = new Random();
            objek = new List<ObjekGame>();

            highScoreManager = new HighScoreManager();

            // Mengambil high score dari penyimpanan
            highScore = highScoreManager.AmbilHighScore();

            MulaiUlang();
        }

        public IReadOnlyList<ObjekGame> Objek
        {
            get { return objek; }
        }

        public void MulaiUlang()
        {
            objek.Clear();

            skor = 0;
            gameOver = false;

            Burung = new Burung(100, 200);
            pipa = new Pipa(450, 250);
            koin = new Koin(300, 250);

            objek.Add(Burung);
            objek.Add(pipa);
            objek.Add(koin);
        }

        public void Perbarui()
        {
            if (gameOver)
                return;

            foreach (ObjekGame item in objek)
            {
                item.Bergerak();
            }

            // Menghitung skor ketika burung melewati pipa
            if (!pipa.SudahDilewati &&
                pipa.X + 65 < Burung.X)
            {
                TambahSkor(1);
                pipa.SudahDilewati = true;
            }

            // Respawn pipa
            if (pipa.X < -65)
            {
                int posisiY = random.Next(170, 400);
                pipa.AturPosisi(500, posisiY);
            }

            // Respawn koin
            if (koin.X < -25)
            {
                koin.AturPosisi(
                    500,
                    random.Next(120, 480)
                );
            }

            PeriksaTabrakan();
        }

        private void TambahSkor(int jumlah)
        {
            skor += jumlah;

            // Memperbarui high score jika skor baru lebih tinggi
            if (skor > highScore)
            {
                highScore = skor;

                highScoreManager.SimpanHighScore(highScore);
            }
        }

        private void PeriksaTabrakan()
        {
            Rectangle areaBurung = new Rectangle(
                Burung.X,
                Burung.Y,
                35,
                30
            );

            // Area pipa atas
            Rectangle pipaAtas = new Rectangle(
                pipa.X,
                0,
                65,
                pipa.Y - pipa.TinggiCelah / 2
            );

            // Area pipa bawah
            int posisiBawah =
                pipa.Y + pipa.TinggiCelah / 2;

            Rectangle pipaBawah = new Rectangle(
                pipa.X,
                posisiBawah,
                65,
                560 - posisiBawah
            );

            // Memeriksa tabrakan dengan pipa dan tanah
            if (areaBurung.IntersectsWith(pipaAtas) ||
                areaBurung.IntersectsWith(pipaBawah) ||
                Burung.Y + 30 >= 560 ||
                Burung.Y < 0)
            {
                gameOver = true;
                return;
            }

            // Memeriksa pengambilan koin
            if (!koin.SudahDiambil)
            {
                Rectangle areaKoin = new Rectangle(
                    koin.X,
                    koin.Y,
                    25,
                    25
                );

                if (areaBurung.IntersectsWith(areaKoin))
                {
                    koin.Ambil();

                    TambahSkor(5);

                    koin.AturPosisi(
                        500,
                        random.Next(120, 480)
                    );
                }
            }
        }
    }
}
