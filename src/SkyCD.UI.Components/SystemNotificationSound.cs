using SkyCD.UI.Sounds;

namespace SkyCD.UI;

/// <summary>Plays the desktop completion sound.</summary>
public static class SystemNotificationSound
{
    public static void Play() => SystemSound.Play(SystemSoundKind.Complete);
}
