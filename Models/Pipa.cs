namespace FlappyBirdRemedial.Models
{
    public class Pipa : ObjekGame
    {
        private int kecepatan;
        private int tinggiCelah;
        private bool sudahDilewati;

        public Pipa(int x, int y) : base(x, y)
        {
            kecepatan = 3;
            tinggiCelah = 160;
            sudahDilewati = false;
        }

        public override void Bergerak()
        {
            x -= kecepatan;
        }

        public void AturPosisi(int posisiX, int posisiY)
        {
            x = posisiX;
            y = posisiY;
            sudahDilewati = false;
        }

        public int TinggiCelah
        {
            get { return tinggiCelah; }
        }

        public bool SudahDilewati
        {
            get { return sudahDilewati; }
            set { sudahDilewati = value; }
        }
    }
}
