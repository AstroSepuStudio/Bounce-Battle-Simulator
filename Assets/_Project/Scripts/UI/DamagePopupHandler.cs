using UnityEngine;
using UnityEngine.Pool;

public class DamagePopupHandler : MonoBehaviour
{
    public static DamagePopupHandler Instance { get; private set; }

    [SerializeField] DamagePopup popupPrefab;
    [SerializeField] Transform poolParent;
    [SerializeField] int defaultCapacity = 20;
    [SerializeField] int maxSize = 60;
    [SerializeField] float randomOffsetRadius = 0.3f;
    [SerializeField] Vector3 spawnOffset = new(0f, 0.5f, 0f);

    ObjectPool<DamagePopup> pool;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        pool = new ObjectPool<DamagePopup>(
            createFunc: CreatePopup,
            actionOnGet: popup => popup.gameObject.SetActive(true),
            actionOnRelease: popup => popup.gameObject.SetActive(false),
            actionOnDestroy: popup => Destroy(popup.gameObject),
            collectionCheck: false,
            defaultCapacity: defaultCapacity,
            maxSize: maxSize);
    }

    DamagePopup CreatePopup()
    {
        DamagePopup popup = Instantiate(popupPrefab, poolParent);
        popup.gameObject.SetActive(false);
        return popup;
    }

    public void ShowDamage(Vector3 worldPosition, float damage, DamageElement element, bool isCrit = false)
    {
        DamagePopup popup = pool.Get();
        Vector2 jitter = Random.insideUnitCircle * randomOffsetRadius;
        Color clr = element switch { 
            DamageElement.Fire => Color.red,
            DamageElement.Ice => Color.cyan,
            DamageElement.Physical => Color.white,
            DamageElement.Electric => Color.yellow,
            DamageElement.Water => Color.blue,
            _ => Color.white };

        popup.Play(worldPosition + spawnOffset + (Vector3)jitter, damage, clr, isCrit, ReturnToPool);
    }

    public void ShowHeal(Vector3 worldPosition, float amount, bool isCrit = false)
    {
        DamagePopup popup = pool.Get();
        Vector2 jitter = Random.insideUnitCircle * randomOffsetRadius;

        popup.Play(worldPosition + spawnOffset + (Vector3)jitter, amount, Color.lightGreen, isCrit, ReturnToPool);
    }

    public void ShowCustomMessage(Vector3 worldPosition, string message)
    {
        DamagePopup popup = pool.Get();
        Vector2 jitter = Random.insideUnitCircle * randomOffsetRadius;
        popup.Play(worldPosition + spawnOffset + (Vector3)jitter, message, ReturnToPool);
    }

    void ReturnToPool(DamagePopup popup)
    {
        pool.Release(popup);
    }
}
