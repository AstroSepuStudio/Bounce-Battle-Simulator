using UnityEngine;

[CreateAssetMenu(fileName = "NewSoundData", menuName = "Audio/Sound Data")]
public class SoundDataSO : ScriptableObject
{
    public AudioClip clip;

    [Range(0f, 1f)]
    public float volume = 1f;
}
