namespace SnakeGame.Presentation.Models
{
    public class Snake
    {
        public List<SnakeSegment> Segments { get; private set; } = new();
        public int Length => Segments.Count;
        public SnakeSegment Head => Segments[0];
        public Snake(int startX, int startY, int startLength)
        {
            for (int i = 0; i < startLength; i++)
            {
                Segments.Add(
                    new SnakeSegment(startX - i, startY));
            }
        }
        public void RemoveTail()
        {
            if (Segments.Count > 0)
                Segments.RemoveAt(Segments.Count - 1);
        }
        public void AddHead(int x, int y)
        {
            Segments.Insert(0, new SnakeSegment(x, y));
        }
        public bool IsCollidingWithItself()
        {
            for (int i = 1; i < Segments.Count; i++)
            {
                if (Head.X == Segments[i].X && Head.Y == Segments[i].Y)
                    return true;
            }
            return false;
        }

    }
}
