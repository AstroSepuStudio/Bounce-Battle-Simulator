using System;
using TMPro;
using UnityEngine;

public class BallHealth : MonoBehaviour
{
    [SerializeField] CharacterStats baseStats = new();
    [SerializeField] TextMeshPro healthTxt;
    float currentHP;

    public CharacterStats Stats { get; private set; }
    public bool IsDead => currentHP <= 0;

    public event Action<HitInfo> OnDamageTaken;
    public event Action<HitInfo> OnDeath;
    public event Action<CharacterStats> OnStatsInitialized;

    void Awake()
    {
        Stats = baseStats.Clone();
        currentHP = Stats.MaxHP;
        UpdateHealthText();
        OnDamageTaken += hit => DamagePopupHandler.Instance.ShowDamage(transform.position, hit.Damage);
    }

    public void ResetHealth()
    {
        currentHP = Stats.MaxHP;
        UpdateHealthText();
    }

    public void InitializeFromWeaponData(CharacterStats runtimeStats)
    {
        Stats = runtimeStats;
        currentHP = Stats.MaxHP;
        UpdateHealthText();
        OnStatsInitialized?.Invoke(Stats);
    }

    public void ApplyDamage(HitInfo hit)
    {
        if (IsDead) return;
        currentHP = Mathf.Clamp(currentHP - hit.Damage, 0, Stats.MaxHP);
        UpdateHealthText();
        OnDamageTaken?.Invoke(hit);
        if (IsDead)
            OnDeath?.Invoke(hit);
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f)
            return;

        currentHP = Mathf.Clamp(currentHP + amount, 0, Stats.MaxHP);
        UpdateHealthText();
    }

    void UpdateHealthText()
    {
        string hpDisplay;

        if (currentHP < 1)
            hpDisplay = $"{Mathf.Round(currentHP * 10) / 10}";
        else
            hpDisplay = $"{Mathf.Round(currentHP)}";

        healthTxt.text = hpDisplay;
    }
}
