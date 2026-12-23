namespace FlappyBirdRemedial.Models
{
    public class Burung : ObjekGame
    {
        private int kecepatan;

        public Burung(int x, int y) : base(x, y)
        {
            kecepatan = 0;
        }

        public override void Bergerak()
        {
            if (kecepatan < 8)
            {
                kecepatan++;
            }

            y += kecepatan;
        }

        public void Terbang()
        {
            kecepatan = -8;
        }
    }
}
