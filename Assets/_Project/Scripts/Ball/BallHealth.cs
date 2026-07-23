using TMPro;
using UnityEngine;

public class BallHealth : MonoBehaviour
{
    [SerializeField] float maxHP = 100;
    [SerializeField] float currentHP;
    [SerializeField] float minDamageSpeed = 6f;
    [SerializeField] float damagePerSpeedUnit = 2f;
    [SerializeField] TextMeshPro healthTxt;

    public bool IsDead => currentHP <= 0;

    void Awake()
    {
        currentHP = maxHP;
    }

    public void ReceiveDamage(float amount)
    {
        currentHP = Mathf.Clamp(currentHP - amount, 0, maxHP);
        healthTxt.text = Mathf.Round(currentHP).ToString();
        if (IsDead)
            Debug.Log($"Ball {gameObject.name} died", this);
    }

    public void ReceiveBounce(float impactSpeed)
    {
        if (impactSpeed < minDamageSpeed)
            return;
        ReceiveDamage((impactSpeed - minDamageSpeed) * damagePerSpeedUnit);
    }
}
