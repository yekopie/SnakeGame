using System.Media;
using System.Windows.Media;

namespace SnakeGame.Presentation.Helpers;

public static class AudioManager
{
    private static readonly SoundPlayer _eatSound = new SoundPlayer("Assets/EatingApple.wav");
    private static readonly SoundPlayer _gameOver = new SoundPlayer("Assets/game_over.wav");
    private static readonly MediaPlayer _menuMusic = new MediaPlayer();

    static AudioManager()
    {
        _menuMusic.Open(new Uri("Assets/Background.mp3", UriKind.Relative));
        _menuMusic.MediaEnded += (s, e) =>
        {
            _menuMusic.Position = TimeSpan.Zero;
            _menuMusic.Play();
        };
    }
    public static void PlayEat()
    {
        _eatSound.Play();
    }

    public static void PlayGameOver()
    {
        _gameOver.Play();
    }
    public static void PlayMenuMusic()
    {
        _menuMusic.Play();
    }

    public static void StopMenuMusic()
    {
        _menuMusic.Stop();
    }
}
