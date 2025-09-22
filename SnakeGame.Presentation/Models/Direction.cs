namespace SnakeGame.Presentation.Models
{
    public class Direction
    {
        public int DX { get; }
        public int DY { get; }

        private Direction(int dx, int dy)
        {
            DX = dx;
            DY = dy;
        }

        public static Direction Up => new(0, -1);
        public static Direction Down => new(0, 1);
        public static Direction Left => new(-1, 0);
        public static Direction Right => new(1, 0);
    }
}
