namespace SnakeGame.Presentation.Helpers
{
    public static class SettingsManager
    {
        private static GameSettings _settings = new GameSettings();

        public static GameSettings Settings => _settings;

        public static void SaveSettings(GameSettings newSettings)
        {
            _settings = newSettings;
        }

        public static void ResetToDefaults()
        {
            _settings = new GameSettings();
        }

    }



}
