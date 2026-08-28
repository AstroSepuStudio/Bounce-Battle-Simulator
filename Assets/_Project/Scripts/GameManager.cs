using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] BallRig playerBall;
    [SerializeField] GameObject gameOverCanvas;
    [SerializeField] TextMeshProUGUI xpTxt;
    [SerializeField] TextMeshProUGUI goldTxt;
    [SerializeField] TextMeshProUGUI currentGoldTxt;
    [SerializeField] RoundSystem roundSystem;

    [Header("XP Rewards")]
    [SerializeField] float mobWaveClearedXP = 50f;
    [SerializeField] float bossClearedXP = 500f;
    [SerializeField] float failedXPPerSecond = 10f;

    [Header("Gold Rewards")]
    [SerializeField] int mobKillGold = 20;
    [SerializeField] int bossKillGold = 250;
    [SerializeField] int waveCompletionGoldPerWave = 20;
    [SerializeField] float failedGoldPerSecond = 2f;

    public bool IsPaused { get; private set; }
    public bool IsGameOver { get; private set; }
    float GoldGainMultiplier => playerBall.Health.Stats.GoldGainMultiplier;

    int roundGold;
    float roundXP;
    int totalGoldEarned;
    float totalXPEarned;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (gameOverCanvas != null)
            gameOverCanvas.SetActive(false);

        currentGoldTxt.SetText("0");
    }

    void Start()
    {
        if (roundSystem != null)
            roundSystem.OnRoundEnded += HandleRoundEnded;

        if (EnemySpawner.Instance != null)
            EnemySpawner.Instance.OnEnemyKilled += HandleEnemyKilled;

        Resume();
    }

    void OnDisable()
    {
        if (roundSystem != null)
            roundSystem.OnRoundEnded -= HandleRoundEnded;

        if (EnemySpawner.Instance != null)
            EnemySpawner.Instance.OnEnemyKilled -= HandleEnemyKilled;

        Resume();
    }

    void HandleEnemyKilled(BallRig enemy)
    {
        bool isBoss = enemy.Health.IsBoss;
        int baseGold = isBoss ? bossKillGold : mobKillGold;
        int gold = Mathf.RoundToInt(baseGold * GoldGainMultiplier);
        Debug.Log($"Base Gold Gain: {baseGold}, Total Gold Gain: {gold}");

        roundGold += gold;
        totalGoldEarned += gold;
        currentGoldTxt.SetText(totalGoldEarned.ToString());
    }

    void HandleRoundEnded(int round, RoundType type, RoundOutcome outcome)
    {
        if (outcome == RoundOutcome.Cleared)
        {
            float xp = type == RoundType.Boss ? bossClearedXP : mobWaveClearedXP;
            int baseGold = waveCompletionGoldPerWave * round;
            int gold = Mathf.RoundToInt(baseGold * GoldGainMultiplier);
            Debug.Log($"Base Gold Gain: {baseGold}, Total Gold Gain: {gold}");

            roundXP += xp;
            roundGold += gold;
            totalXPEarned += xp;
            totalGoldEarned += gold;
        }
        else
        {
            float elapsed = roundSystem.RoundElapsedTime;
            float xp = failedXPPerSecond * elapsed;
            int gold = Mathf.RoundToInt(failedGoldPerSecond * elapsed * GoldGainMultiplier);

            roundXP += xp;
            roundGold += gold;
            totalXPEarned += xp;
            totalGoldEarned += gold;
        }

        FlushPendingRewards();
        currentGoldTxt.SetText(totalGoldEarned.ToString());
    }

    void FlushPendingRewards()
    {
        if (roundGold > 0)
        {
            SaveDataManager.Instance.Currency.AddGold(roundGold);
            roundGold = 0;
        }

        if (roundXP > 0f)
        {
            SaveDataManager.Instance.Experience.AddExperience(roundXP);
            roundXP = 0f;
        }
    }

    void ShowRunTotals()
    {
        xpTxt.SetText($"+{Mathf.RoundToInt(totalXPEarned)} xp");
        goldTxt.SetText($"+{totalGoldEarned} gold");
    }

    public void TriggerGameOver()
    {
        if (IsGameOver) return;
        IsGameOver = true;

        if (roundSystem != null && roundSystem.IsRoundActive)
            roundSystem.EndCurrentRound(RoundOutcome.Failed);
        else if (roundGold > 0 || roundXP > 0f)
            FlushPendingRewards();

        ShowRunTotals();

        if (gameOverCanvas != null)
            gameOverCanvas.SetActive(true);

        Pause();
    }

    public void Pause()
    {
        if (IsPaused) return;
        IsPaused = true;
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        if (!IsPaused) return;
        IsPaused = false;
        Time.timeScale = 1f;
    }
}
