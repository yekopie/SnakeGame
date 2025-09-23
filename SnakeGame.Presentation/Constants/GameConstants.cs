namespace SnakeGame.WpfUI.Constants
{
    public class GameConstants
    {
        public const int CellSize = 20; // Size of each cell in the grid
        public const int BoardWidth = 25;  // Number of cells horizontally
        public const int BoardHeight = 25;  // Number of cells vertically
        public const int StartSnakeLength = 3; // Initial length of the snake
        public const int GameStartSpeed = 100; // Initial speed of the game in milliseconds
        public static int HalfOf(int size) => size / 2;
    }
}
