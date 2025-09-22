using SnakeGame.Presentation.Constants;
using SnakeGame.Presentation.Helpers;
using SnakeGame.Presentation.Models;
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
        private bool _isPaused = true;
        private Key? _lastKeyPressed;
        private DateTime _lastUpdateTime = DateTime.Now;
        private TimeSpan _snakeSpeed;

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
            if (_isPaused)
                AudioManager.PlayMenuMusic();

            var board = new Board(_gameSettings.GridSize.width, _gameSettings.GridSize.height, GameConstants.CellSize);
            _engine = new GameEngine(board);
            _renderer = new WpfRenderer(GameBoard, board.Width, board.Height, board.CellSize);
        }
        private void Restart()
        {
            if (!_engine.IsGameOver)
                return;

            _lastKeyPressed = null;
            _lastUpdateTime = DateTime.Now;
            _isPaused = false;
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
                CompositionTarget.Rendering -= GameLoop!;
                return;
            }

            if (!_isPaused)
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

            // Oyunu başlat
            _isPaused = false;
            _lastUpdateTime = DateTime.Now;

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
            var snakeSpeed = (int)SpeedSlider.Value;
            var soundOn = SoundCheck.IsChecked ?? false;
            _gameSettings.EnableSoundEffects = soundOn;
            _gameSettings.GridSize = (gridSize[0], gridSize[1]);
            _gameSettings.SnakeBodyColor = selectedSnakeBodyColor ?? default!;
            _gameSettings.SnakeHeadColor = selectedSnakeHeadColor ?? default!;
            _gameSettings.SnakeSpeed = 200 - snakeSpeed;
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
                PauseText.Visibility = Visibility.Collapsed;
                GameBoard.Visibility = Visibility.Collapsed;
                MenuGrid.Visibility = Visibility.Visible;

                CompositionTarget.Rendering -= GameLoop!;
                _isPaused = true;
                return;
            }
            if (e.Key == Key.Space)
            {
                _isPaused = !_isPaused;

                if (_isPaused)
                {
                    CompositionTarget.Rendering -= GameLoop!;
                    PauseText.Visibility = Visibility.Visible; // PAUSED yazısı göster
                }
                else
                {
                    CompositionTarget.Rendering += GameLoop!;
                    PauseText.Visibility = Visibility.Collapsed; // kaldır
                    _lastUpdateTime = DateTime.Now; // zaman damgasını resetle
                }

                return;
            }

            if (e.Key == _lastKeyPressed)
                return;

            switch (e.Key)
            {
                case Key.Up: _engine.ChangeDirection(Direction.Up); break;
                case Key.Down: _engine.ChangeDirection(Direction.Down); break;
                case Key.Left: _engine.ChangeDirection(Direction.Left); break;
                case Key.Right: _engine.ChangeDirection(Direction.Right); break;
            }

            _lastKeyPressed = e.Key;
        }

    }
}
