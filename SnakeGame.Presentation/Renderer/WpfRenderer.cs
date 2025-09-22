using SnakeGame.Presentation.Helpers;
using SnakeGame.Presentation.Models;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

public class WpfRenderer
{
    private readonly Canvas _canvas;
    private readonly int _cellSize;
    private readonly Dictionary<SnakeSegment, Rectangle> _segmentMap = new();
    private Rectangle _foodRect = null!;
    //private bool _foodToggle = true;

    public WpfRenderer(Canvas canvas, int boardWidth, int boardHeight, int cellSize)
    {
        _canvas = canvas;
        _cellSize = cellSize;
        var grid = SettingsManager.Settings.GridSize;
        DrawGrid(grid.width, grid.height, _cellSize);
    }
    public void Draw(GameEngine engine)
    {
        UpdateSnake(engine.Snake);
        UpdateFood(engine.Food);
    }
    public void UpdateGrid()
    {
        if (_canvas.Children.OfType<Line>().Any())
        {
            var oldLines = _canvas.Children
                 .OfType<Line>()
                 .Where(l => Canvas.GetZIndex(l) == 0)
                 .ToList();
            foreach (var line in oldLines)
                _canvas.Children.Remove(line);
        }
        var grid = SettingsManager.Settings.GridSize;
        DrawGrid(grid.width, grid.height, _cellSize);
    }
    private void DrawGrid(int boardWidth, int boardHeight, int cellSize)
    {

        for (int x = 0; x <= boardWidth; x++)
        {
            var line = new Line
            {
                X1 = x * cellSize,
                Y1 = 0,
                X2 = x * cellSize,
                Y2 = boardHeight * cellSize,
                Stroke = Brushes.Gray,
                StrokeThickness = 0.05
            };
            Canvas.SetZIndex(line, 0); // arka plan
            _canvas.Children.Add(line);
        }



        for (int y = 0; y <= boardHeight; y++)
        {
            var line = new Line
            {
                X1 = 0,
                Y1 = y * cellSize,
                X2 = boardWidth * cellSize,
                Y2 = y * cellSize,
                Stroke = Brushes.Gray,
                StrokeThickness = 0.05
            };
            Canvas.SetZIndex(line, 0);
            _canvas.Children.Add(line);
        }
    }
    private void UpdateSnake(Snake snake)
    {

        // Yeni segmentleri ekle
        foreach (var segment in snake.Segments)
        {
            if (!_segmentMap.ContainsKey(segment))
            {
                var rect = new Rectangle
                {
                    Width = _cellSize,
                    Height = _cellSize,
                    Stroke = Brushes.Black,
                    StrokeThickness = 1
                };
                Canvas.SetZIndex(rect, 1);
                _canvas.Children.Add(rect);
                _segmentMap[segment] = rect;
            }

            var tempForRect = _segmentMap[segment];
            if (segment == snake.Head)
                tempForRect.Fill = SettingsManager.Settings.SnakeHeadColor;
            else tempForRect.Fill = SettingsManager.Settings.SnakeBodyColor;

            // Pozisyonu güncelle
            var r = _segmentMap[segment];

            Canvas.SetLeft(r, segment.X * _cellSize);
            Canvas.SetTop(r, segment.Y * _cellSize);
        }

        // Kuyruğu çıkar (dictionary'de olup artık Snake'de olmayan segmentleri sil)
        var removedSegments = new List<SnakeSegment>();
        foreach (var key in _segmentMap.Keys)
        {
            if (!snake.Segments.Contains(key))
            {
                _canvas.Children.Remove(_segmentMap[key]);
                removedSegments.Add(key);
            }
        }
        foreach (var key in removedSegments)
            _segmentMap.Remove(key);
    }

    private void UpdateFood(Food food)
    {
        if (_foodRect == null)
        {
            _foodRect = new Rectangle
            {
                Width = _cellSize,
                Height = _cellSize,
                Fill = Brushes.Red
            };
            _canvas.Children.Add(_foodRect);
        }
        Canvas.SetZIndex(_foodRect, 1);
        Canvas.SetLeft(_foodRect, food.X * _cellSize);
        Canvas.SetTop(_foodRect, food.Y * _cellSize);

        //// Yanıp sönme efekti
        //_foodToggle = !_foodToggle;
        //_foodRect.Fill = _foodToggle ? Brushes.Red : Brushes.Yellow;
    }
    public void Restart()
    {
        foreach (var segment in _segmentMap.Values)
            _canvas.Children.Remove(segment);
        _segmentMap.Clear();
    }
}
