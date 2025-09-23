using SnakeGame.WpfUI.Constants;
using SnakeGame.WpfUI.Helpers;
using SnakeGame.WpfUI.Models;
public class GameEngine
{
    private readonly Board _board;
    public Snake Snake { get; private set; }
    public Food Food { get; private set; }
    private Direction _currentDirection = Direction.Right;
    // hareketten önce başka bir hareket yapıldığında ters yöne dönmemesi için kuyruğa alıyoruz
    private Direction _queuedDirection = Direction.Right;
    public bool IsGameOver { get; private set; } = false;
    public GameEngine(Board board)
    {
        _board = board;
        Snake = new Snake(board.Width / 2, board.Height / 2, GameConstants.StartSnakeLength);

        Food = new Food(_board);
    }

    public void ChangeDirection(Direction direction)
    {
        if (_currentDirection.DX + direction.DX == 0 &&
         _currentDirection.DY + direction.DY == 0)
        {
            return; // tersine dönemez
        }

        _queuedDirection = direction;
    }

    public void Update()
    {
        _currentDirection = _queuedDirection;
        var newX = Snake.Head.X + _currentDirection.DX;
        var newY = Snake.Head.Y + _currentDirection.DY;
        if(SettingsManager.Settings.NoWalls)
        {
            newX = (newX + _board.Width) % _board.Width;
            newY = (newY + _board.Height) % _board.Height;
        }
        else
        {
            if (!_board.IsInsideBoard(newX, newY))
            {
                if (SettingsManager.Settings.EnableSoundEffects)
                    AudioManager.PlayGameOver();
                IsGameOver = true;
                return;
            }
        }
        if (Snake.IsCollidingWithItself())
        {
            if (SettingsManager.Settings.EnableSoundEffects)
                AudioManager.PlayGameOver();
            IsGameOver = true;
            return;
        }
        Snake.AddHead(newX, newY);

        if (Snake.Head.X == Food.X && Snake.Head.Y == Food.Y)
        {
            if (SettingsManager.Settings.EnableSoundEffects)
                AudioManager.PlayEat();
            Food = new Food(_board);
        }
        else
        {
            Snake.RemoveTail();
        }
    }
    public void ResizeBoard(int width, int height, int? cellSize)
    {
        _board.Resize(width, height, cellSize);
    }
    public void Restart()
    {
        _currentDirection = Direction.Right;
        _queuedDirection = Direction.Right;
        IsGameOver = false;
        Snake = new Snake(_board.Width / 2, _board.Height / 2, GameConstants.StartSnakeLength);

        Food = new Food(_board);
    }
}