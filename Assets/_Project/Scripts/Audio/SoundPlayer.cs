using UnityEngine;

public class SoundPlayer : MonoBehaviour
{
    [SerializeField] private SoundDataSO sound;

    public void Play()
    {
        if (sound == null)
        {
            Debug.LogWarning("SoundPlayer: no SoundData assigned on " + gameObject.name);
            return;
        }

        AudioManager.Instance.PlaySound(sound);
    }
}
