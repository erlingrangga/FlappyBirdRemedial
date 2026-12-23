namespace FlappyBirdRemedial.Models
{
    public class Koin : ObjekGame
    {
        private bool sudahDiambil;

        public Koin(int x, int y) : base(x, y)
        {
            sudahDiambil = false;
        }

        public override void Bergerak()
        {
            x -= 2;
        }

        public void Ambil()
        {
            sudahDiambil = true;
        }

        public bool SudahDiambil
        {
            get { return sudahDiambil; }
        }

        public void AturPosisi(int posisiX, int posisiY)
        {
            x = posisiX;
            y = posisiY;
            sudahDiambil = false;
        }
    }
}
