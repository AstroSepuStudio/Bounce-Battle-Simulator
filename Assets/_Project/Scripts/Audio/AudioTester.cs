using UnityEngine;

public class AudioTester : MonoBehaviour
{
    [SerializeField] private SoundDataSO[] sounds;
    [SerializeField] private int currentIndex;

    public void PlayCurrent()
    {
        if (!HasSounds()) return;

        AudioManager.Instance.PlaySound(sounds[currentIndex]);
    }

    public void Next()
    {
        if (!HasSounds()) return;

        currentIndex = (currentIndex + 1) % sounds.Length;
        PlayCurrent();
    }

    public void Previous()
    {
        if (!HasSounds()) return;

        currentIndex = (currentIndex - 1 + sounds.Length) % sounds.Length;
        PlayCurrent();
    }

    private bool HasSounds()
    {
        if (sounds == null || sounds.Length == 0)
        {
            Debug.LogWarning("AudioTester: no sounds assigned.");
            return false;
        }

        return true;
    }
}
