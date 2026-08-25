using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private int poolSize = 8;

    private AudioSource[] pool;
    private int nextPoolIndex;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        InitializePool();
    }

    private void InitializePool()
    {
        pool = new AudioSource[poolSize];

        for (int i = 0; i < poolSize; i++)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            pool[i] = source;
        }
    }

    public void PlaySound(SoundDataSO soundData)
    {
        if (soundData == null || soundData.clip == null)
        {
            Debug.LogWarning("[AudioManager] tried to play a null SoundData or AudioClip.");
            return;
        }

        AudioSource source = GetAvailableSource();
        source.clip = soundData.clip;
        source.volume = soundData.volume;
        source.Play();
    }

    private AudioSource GetAvailableSource()
    {
        foreach (AudioSource source in pool)
        {
            if (!source.isPlaying)
                return source;
        }

        AudioSource fallback = pool[nextPoolIndex];
        nextPoolIndex = (nextPoolIndex + 1) % pool.Length;
        return fallback;
    }
}
