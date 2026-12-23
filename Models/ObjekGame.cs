namespace FlappyBirdRemedial.Models
{
    public abstract class ObjekGame
    {
        protected int x;
        protected int y;

        public ObjekGame(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public abstract void Bergerak();

        public int X
        {
            get { return x; }
        }

        public int Y
        {
            get { return y; }
        }
    }
}
