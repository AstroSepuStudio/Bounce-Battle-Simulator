using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum RoundType { MobWave, Boss }
public enum RoundOutcome { Cleared, Failed }

public class RoundSystem : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI roundTxt;
    [SerializeField] int bossInterval = 5;
    [SerializeField] float runTimeUpdateInterval = 1f;
    [SerializeField] bool playOnStart = true;
    public int BossInterval => bossInterval;

    public int CurrentRound { get; private set; }
    public float RunTime { get; private set; }
    public float RoundElapsedTime { get; private set; }
    public bool IsRoundActive { get; private set; }
    public RoundType CurrentRoundType => GetRoundType(CurrentRound);

    public event Action<float> OnRunTimeUpdated;
    public event Action<int, RoundType> OnRoundStarted;
    public event Action<int, RoundType, RoundOutcome> OnRoundEnded;
    public event Action<int> OnBossRoundStarted;
    public event Action<int> OnCycleCompleted;

    float runTimeUpdateTimer;

    private void Start()
    {
        if (playOnStart)
            StartNextRound();
    }

    void Update()
    {
        RunTime += Time.deltaTime;

        if (IsRoundActive)
            RoundElapsedTime += Time.deltaTime;

        runTimeUpdateTimer += Time.deltaTime;
        if (runTimeUpdateTimer >= runTimeUpdateInterval)
        {
            runTimeUpdateTimer = 0f;
            OnRunTimeUpdated?.Invoke(RunTime);
        }
    }

    public void StartNextRound()
    {
        if (IsRoundActive)
        {
            Debug.LogWarning("StartNextRound called while a round is already active.", this);
            return;
        }

        CurrentRound++;
        RoundElapsedTime = 0f;
        IsRoundActive = true;

        RoundType type = CurrentRoundType;
        OnRoundStarted?.Invoke(CurrentRound, type);

        if (type == RoundType.Boss)
            OnBossRoundStarted?.Invoke(CurrentRound);

        roundTxt.SetText($"Round {CurrentRound}");

        GameManager.Instance.Resume();
    }

    public void EndCurrentRound(RoundOutcome outcome)
    {
        if (!IsRoundActive)
            return;

        IsRoundActive = false;
        RoundType type = CurrentRoundType;
        OnRoundEnded?.Invoke(CurrentRound, type, outcome);

        if (outcome == RoundOutcome.Cleared && type == RoundType.Boss)
            OnCycleCompleted?.Invoke(CurrentRound / bossInterval);

        GameManager.Instance.Pause();
    }

    RoundType GetRoundType(int round)
    {
        return round > 0 && round % bossInterval == 0 ? RoundType.Boss : RoundType.MobWave;
    }

    public void ReturnToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
