using UnityEngine;

public static class GameSoundEffects
{
    public static void playSound(AudioClip sound, Vector3 position)
    {
        if (sound != null)
        {
            AudioSource.PlayClipAtPoint(sound, position);
        }
    }
}