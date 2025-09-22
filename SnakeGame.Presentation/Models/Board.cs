namespace SnakeGame.Presentation.Models
{

    public class Board
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        public int CellSize { get; private set; }

        public int TotalWidth => Width * CellSize;
        public int TotalHeight => Height * CellSize;

        private static readonly Random _random = new();

        public Board(int width, int height, int cellSize)
        {
            Width = width;
            Height = height;
            CellSize = cellSize;
        }

        public bool IsInsideBoard(int x, int y) =>
            x >= 0 && x < Width && y >= 0 && y < Height;

        public (int x, int y) GetRandomPosition() =>
            (_random.Next(0, Width), _random.Next(0, Height));

        public void Resize(int newWidth, int newHeight, int? newCellSize = null)
        {
            Width = newWidth;
            Height = newHeight;
            if (newCellSize.HasValue)
                CellSize = newCellSize.Value;
        }
    }
}
