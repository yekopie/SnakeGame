using System.Windows.Media;

namespace SnakeGame.WpfUI.Helpers
{
    public class GameSettings
    {
        public bool EnableMusic { get; set; } = true;
        public bool EnableSoundEffects { get; set; } = true;
        public int SnakeSpeed { get; set; } = 100; //ms per move
        public (int width, int height) GridSize { get; set; } = (25, 25);
        public Brush SnakeBodyColor { get; set; } = Brushes.White;
        public Brush SnakeHeadColor { get; set; } = Brushes.Aqua;
        public bool NoWalls { get; set; } = false;
    }



}
