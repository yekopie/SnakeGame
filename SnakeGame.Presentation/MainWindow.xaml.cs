using SnakeGame.WpfUI.Constants;
using SnakeGame.WpfUI.Helpers;
using SnakeGame.WpfUI.Models;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
namespace SnakeGame.Presentation
{
    public partial class MainWindow : Window
    {
        private GameEngine _engine;
        private WpfRenderer _renderer;
        private GameSettings _gameSettings = SettingsManager.Settings;
        private GameState _gameState = GameState.Menu;
        private DateTime _lastUpdateTime = DateTime.Now;
        private TimeSpan _snakeSpeed;
        private bool _isStarted = false;
        public MainWindow()
        {
            InitializeComponent();
            _snakeSpeed = TimeSpan.FromMilliseconds(_gameSettings.SnakeSpeed);
            this.Loaded += (_, __) =>
            {
                this.Focusable = true;
                this.Focus();
                Keyboard.Focus(this);
            };
            if (_gameState == GameState.Menu)
                AudioManager.PlayMenuMusic();
            var board = new Board(_gameSettings.GridSize.width, _gameSettings.GridSize.height, GameConstants.CellSize);
            _engine = new GameEngine(board);
            _renderer = new WpfRenderer(GameBoard, board.Width, board.Height, board.CellSize);
        }
        private void Restart()
        {
            if (!_engine.IsGameOver)
                return;

            _lastUpdateTime = DateTime.Now;
            _gameState = GameState.Running;
            _engine.Restart();
            _renderer.Restart();

        }
        private void GameLoop(object sender, EventArgs e)
        {
            if (_engine.IsGameOver)
            {
                GameBoard.Visibility = Visibility.Collapsed;
                MenuGrid.Visibility = Visibility.Visible;
                TextBoard.Text = "Game Over";
                StartButton.Content = "Restart";
                _gameState = GameState.GameOver;
                CompositionTarget.Rendering -= GameLoop!;
                return;
            }

            if (_gameState == GameState.Running)
            {
                // Yılan hareketi sadece belirli hızda
                var now = DateTime.Now;
                if (now - _lastUpdateTime >= _snakeSpeed)
                {
                    _engine.Update();
                    _lastUpdateTime = now;
                }
            }

            // Her frame çiz
            _renderer.Draw(_engine);
        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            if (_engine.IsGameOver)
                Restart();

            MenuGrid.Visibility = Visibility.Collapsed;
            GameBoard.Visibility = Visibility.Visible;

            _lastUpdateTime = DateTime.Now;
            _gameState = GameState.Running;
            _isStarted = true;
            CompositionTarget.Rendering += GameLoop!;
        }
        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            GameSettings.Visibility = Visibility.Visible;
            MenuGrid.Visibility = Visibility.Collapsed;
        }
        private void SaveSettings_Click(object sender, RoutedEventArgs e)
        {
            var selectedSize = (GridSizeCombo.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "25x25";
            var gridSize = selectedSize.Split('x').Select(int.Parse).ToArray();
            var selectedSnakeHeadColor = ColorBrushConverter.ColorConverter(
                (HeadColorCombo.SelectedItem as ComboBoxItem)?.Tag.ToString()
                ?? "aqua");
            var selectedSnakeBodyColor = ColorBrushConverter.ColorConverter(
                (BodyColorCombo.SelectedItem as ComboBoxItem)?.Tag.ToString()
                ?? "white");
            _gameSettings.EnableMusic = MusicCheck.IsChecked ?? true;
            _gameSettings.EnableSoundEffects = SoundCheck.IsChecked ?? false;
            _gameSettings.GridSize = (gridSize[0], gridSize[1]);
            _gameSettings.SnakeBodyColor = selectedSnakeBodyColor ?? default!;
            _gameSettings.SnakeHeadColor = selectedSnakeHeadColor ?? default!;
            _gameSettings.SnakeSpeed = 200 - (int)SpeedSlider.Value;
            _gameSettings.NoWalls = NoWalls.IsChecked ?? false;
            this.Width = _gameSettings.GridSize.width * GameConstants.CellSize + 20;
            this.Height = _gameSettings.GridSize.height * GameConstants.CellSize + 40;
            _engine.ResizeBoard(_gameSettings.GridSize.width,
                _gameSettings.GridSize.height,
                GameConstants.CellSize);

            if (_gameSettings.EnableMusic)
            {
                AudioManager.PlayMenuMusic();
            }
            else
            {
                AudioManager.StopMenuMusic();
            }

            _snakeSpeed = TimeSpan.FromMilliseconds(_gameSettings.SnakeSpeed);
            SettingsManager.SaveSettings(_gameSettings);
            _renderer.UpdateGrid();
            GameSettings.Visibility = Visibility.Collapsed;
            MenuGrid.Visibility = Visibility.Visible;
        }
        private void BackToMenu_Click(object sender, RoutedEventArgs e)
        {
            GameSettings.Visibility = Visibility.Collapsed;
            MenuGrid.Visibility = Visibility.Visible;
        }
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape && GameBoard.Visibility == Visibility.Visible)
            {
                _gameState = GameState.Menu;
                PauseText.Visibility = Visibility.Collapsed;
                GameBoard.Visibility = Visibility.Collapsed;
                MenuGrid.Visibility = Visibility.Visible;
                if (_gameState == GameState.Menu && _isStarted)
                    StartButton.Content = "Continue";
                CompositionTarget.Rendering -= GameLoop!;
                return;
            }
            if (e.Key == Key.Space)
            {
                if (_gameState == GameState.Running)
                {
                    _gameState = GameState.Paused;
                    CompositionTarget.Rendering -= GameLoop!;
                    PauseText.Visibility = Visibility.Visible;
                }
                else if (_gameState == GameState.Paused)
                {
                    _gameState = GameState.Running;
                    CompositionTarget.Rendering += GameLoop!;
                    PauseText.Visibility = Visibility.Collapsed;
                    _lastUpdateTime = DateTime.Now;
                }
                return;
            }


            switch (e.Key)
            {
                case Key.Up: _engine.ChangeDirection(Direction.Up); break;
                case Key.Down: _engine.ChangeDirection(Direction.Down); break;
                case Key.Left: _engine.ChangeDirection(Direction.Left); break;
                case Key.Right: _engine.ChangeDirection(Direction.Right); break;
            }

        }

    }
}
