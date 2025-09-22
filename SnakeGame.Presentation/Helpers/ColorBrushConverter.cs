using System.Windows.Media;

namespace SnakeGame.Presentation.Helpers
{
    public static class ColorBrushConverter
    {
        public static Brush? ColorConverter(string colorName)
        {
            return (Brush?)new BrushConverter().ConvertFromString(colorName);
        }
    }



}
