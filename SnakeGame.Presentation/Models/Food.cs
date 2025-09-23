namespace SnakeGame.WpfUI.Models;

public class Food
{
    public int X { get; set; }
    public int Y { get; set; }

    public Food(Board board)
    {
        var (x, y) = board.GetRandomPosition();
        X = x;
        Y = y;
    }
}
