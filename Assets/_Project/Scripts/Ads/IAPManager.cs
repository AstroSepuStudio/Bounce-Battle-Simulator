using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Purchasing;

public class IAPManager : MonoBehaviour
{
    public static IAPManager Instance { get; private set; }

    public const string Diamonds320 = "diamonds_320";
    public const string Diamonds800 = "diamonds_800";
    public const string Diamonds1600 = "diamonds_1600";
    public const string Diamonds3200 = "diamonds_3200";
    public const string Diamonds8000 = "diamonds_8000";
    public const string StarterPack = "starter_pack";
    public const string AdFreeSubscription = "adfree_subscription";
    public const string MonthlyDiamondsSubscription = "monthly_diamonds_subscription";

    static readonly Dictionary<string, int> DiamondPackAmounts = new()
    {
        { Diamonds320, 320 },
        { Diamonds800, 800 },
        { Diamonds1600, 1600 },
        { Diamonds3200, 3200 },
        { Diamonds8000, 8000 },
    };

    StoreController storeController;
    bool isInitialized;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    async void Start()
    {
        storeController = UnityIAPServices.StoreController();

        storeController.OnPurchasePending += HandlePurchasePending;
        storeController.OnPurchaseConfirmed += HandlePurchaseConfirmed;
        storeController.OnPurchaseFailed += HandlePurchaseFailed;
        storeController.OnPurchasesFetched += HandlePurchasesFetched;

        await storeController.Connect();

        var products = new List<ProductDefinition>
        {
            new(Diamonds320, ProductType.Consumable),
            new(Diamonds800, ProductType.Consumable),
            new(Diamonds1600, ProductType.Consumable),
            new(Diamonds3200, ProductType.Consumable),
            new(Diamonds8000, ProductType.Consumable),
            new(StarterPack, ProductType.NonConsumable),
            new(AdFreeSubscription, ProductType.Subscription),
            new(MonthlyDiamondsSubscription, ProductType.Subscription),
        };

        storeController.OnProductsFetched += HandleProductsFetched;
        storeController.FetchProducts(products);
    }

    void HandleProductsFetched(List<Product> products)
    {
        isInitialized = true;
        MessageWindowManager.Instance.Show("IAP", $"Products fetched: {products.Count}");
        storeController.FetchPurchases();
    }

    void HandlePurchasePending(PendingOrder order)
    {
        string productId = order.CartOrdered.Items().FirstOrDefault()?.Product.definition.id;
        MessageWindowManager.Instance.Show("Purchase Pending", productId ?? "(unknown product)");
        storeController.ConfirmPurchase(order);
    }

    void HandlePurchaseConfirmed(Order order)
    {
        string productId = order.CartOrdered.Items().FirstOrDefault()?.Product.definition.id;
        if (string.IsNullOrEmpty(productId)) return;

        MessageWindowManager.Instance.Show("Purchase Confirmed", productId);
        GrantProduct(productId);
    }

    void HandlePurchasesFetched(Orders orders)
    {
        bool adFreeStillActive = false;

        foreach (var confirmed in orders.ConfirmedOrders)
        {
            string productId = confirmed.CartOrdered.Items().FirstOrDefault()?.Product.definition.id;
            if (productId == AdFreeSubscription)
                adFreeStillActive = true;
            else if (productId == MonthlyDiamondsSubscription)
                SaveDataManager.Instance.IAP.ActivateMonthlySubscription();
            else if (productId == StarterPack)
                SaveDataManager.Instance.IAP.GrantStarterPack();
        }

        SaveDataManager.Instance.IAP.SetAdFreeActive(adFreeStillActive);
        SaveDataManager.Instance.IAP.TryClaimDailySubscriptionDiamonds();
    }

    void HandlePurchaseFailed(FailedOrder order)
    {
        string productId = order.CartOrdered.Items().FirstOrDefault()?.Product?.definition.id;
        Debug.LogWarning($"[IAPManager] Purchase failed for '{productId}': {order.FailureReason}");
        MessageWindowManager.Instance.Show("Purchase FAILED", $"{productId}: {order.FailureReason}");
    }

    void GrantProduct(string productId)
    {
        if (DiamondPackAmounts.TryGetValue(productId, out int amount))
        {
            SaveDataManager.Instance.IAP.GrantDiamondPack(amount);
            return;
        }

        switch (productId)
        {
            case StarterPack:
                SaveDataManager.Instance.IAP.GrantStarterPack();
                break;

            case AdFreeSubscription:
                SaveDataManager.Instance.IAP.SetAdFreeActive(true);
                break;

            case MonthlyDiamondsSubscription:
                SaveDataManager.Instance.IAP.ActivateMonthlySubscription();
                break;
        }
    }

    public bool IsReady() => isInitialized;

    public void Buy(string productId)
    {
        if (!isInitialized)
        {
            Debug.LogWarning("[IAPManager] Store not initialized yet.");
            MessageWindowManager.Instance.Show("IAP Blocked", "Store not initialized yet.");
            return;
        }

        storeController.PurchaseProduct(productId);
    }
}
