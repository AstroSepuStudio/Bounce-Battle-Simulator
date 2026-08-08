using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static DetailsPanel;

[RequireComponent(typeof(RectTransform))]
public class SpellCard : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("References")]
    [SerializeField] RectTransform cardRect;
    [SerializeField] TextMeshProUGUI nameTxt;
    [SerializeField] GameObject cooldownGO;
    [SerializeField] TextMeshProUGUI cooldownTxt;
    [SerializeField] Image iconImg;
    [SerializeField] Image borderImg;

    [SerializeField] Canvas parentCanvas;
    [SerializeField] Camera gameCamera;
    [SerializeField] DetailsPanel detailsPanel;

    [Header("Drag / Activation")]
    [SerializeField] float activationThreshold = 150f;
    [SerializeField] float returnDuration = 0.2f;
    [SerializeField] AnimationCurve returnCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Hold to Inspect")]
    [SerializeField] float holdStillDuration = 0.3f;

    SpellSkill data;
    Vector2 originAnchoredPosition;
    bool dragStarted;
    bool interactionLocked;
    bool pastThreshold;
    Coroutine holdRoutine;
    Coroutine returnRoutine;

    public event Action<SpellCard> OnActivated;

    void Awake()
    {
        if (cardRect == null)
            cardRect = (RectTransform)transform;
        if (parentCanvas == null)
            parentCanvas = GetComponentInParent<Canvas>();
        if (gameCamera == null)
            gameCamera = Camera.main;
    }

    public void SetData(SpellSkill spellSkill)
    {
        data = spellSkill;
        Refresh();
    }

    void Update()
    {
        if (data != null)
            Refresh();
    }

    public void Refresh()
    {
        if (data == null)
            return;

        iconImg.sprite = data.Data.Icon;
        nameTxt.text = data.Data.SpellName;
        Color tierColor = ColorUtility.GetColor(data.Data.Tier);
        borderImg.color = data.IsReady ? tierColor : Color.gray;
        iconImg.color = data.IsReady ? Color.white : new Color(1f, 1f, 1f, 0.5f);

        if (data.IsReady)
            cooldownGO.SetActive(false);
        else
        {
            cooldownGO.SetActive(true);
            cooldownTxt.SetText($"- {Mathf.Round(data.CooldownRemaining)} -");
        }
    }

    Vector2 ScreenToWorld(Vector2 screenPosition)
    {
        if (gameCamera == null)
            return Vector2.zero;

        Vector3 screenPoint = new Vector3(screenPosition.x, screenPosition.y, -gameCamera.transform.position.z);
        return gameCamera.ScreenToWorldPoint(screenPoint);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (data == null || interactionLocked)
            return;

        CancelReturnRoutine();
        dragStarted = false;
        pastThreshold = false;
        originAnchoredPosition = cardRect.anchoredPosition;

        holdRoutine = StartCoroutine(HoldCheckRoutine());
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        CancelHoldRoutine();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (data == null || interactionLocked)
            return;

        CancelHoldRoutine();

        dragStarted = true;
        cardRect.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!dragStarted || interactionLocked)
            return;

        float scaleFactor = parentCanvas != null ? parentCanvas.scaleFactor : 1f;
        cardRect.anchoredPosition += eventData.delta / scaleFactor;

        if (!data.IsReady) return;

        float verticalOffset = cardRect.anchoredPosition.y - originAnchoredPosition.y;
        bool isPastNow = verticalOffset >= activationThreshold;
        Vector2 worldPosition = ScreenToWorld(eventData.position);

        if (isPastNow != pastThreshold)
        {
            pastThreshold = isPastNow;
            data.OnThresholdChanged(pastThreshold, worldPosition);
            if (cardRect != null)
                cardRect.gameObject.SetActive(!pastThreshold);
        }

        if (pastThreshold)
            data.OnThresholdHeld(worldPosition);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (interactionLocked)
            return;

        dragStarted = false;

        if (cardRect != null)
            cardRect.gameObject.SetActive(true);

        if (pastThreshold && data.IsReady)
        {
            Vector2 worldPosition = ScreenToWorld(eventData.position);
            data.OnThresholdChanged(false, worldPosition);
            TriggerActivation(worldPosition);
        }
        else
        {
            SnapBack();
        }
    }

    IEnumerator HoldCheckRoutine()
    {
        yield return new WaitForSeconds(holdStillDuration);
        holdRoutine = null;
        ShowDetails();
    }

    void CancelHoldRoutine()
    {
        if (holdRoutine == null)
            return;
        StopCoroutine(holdRoutine);
        holdRoutine = null;
    }

    void ShowDetails()
    {
        if (data == null || detailsPanel == null)
            return;

        interactionLocked = true;
        detailsPanel.OnHidden += HandleDetailsHidden;

        var info = new DetailInfo(data.Data.Icon, data.Data.SpellName, data.BuildDescription(0, data.CurrentLevel), data.Data.Tier, data.CurrentLevel);
        detailsPanel.Show(info);
    }

    void HandleDetailsHidden()
    {
        detailsPanel.OnHidden -= HandleDetailsHidden;
        interactionLocked = false;
    }

    void TriggerActivation(Vector2 worldPosition)
    {
        data.TryActivate(worldPosition);
        OnActivated?.Invoke(this);
        SnapBack();
    }

    void SnapBack()
    {
        CancelReturnRoutine();
        returnRoutine = StartCoroutine(ReturnRoutine());
    }

    void CancelReturnRoutine()
    {
        if (returnRoutine == null)
            return;
        StopCoroutine(returnRoutine);
        returnRoutine = null;
    }

    IEnumerator ReturnRoutine()
    {
        Vector2 start = cardRect.anchoredPosition;
        float t = 0f;

        while (t < returnDuration)
        {
            t += Time.unscaledDeltaTime;
            float eased = returnCurve.Evaluate(Mathf.Clamp01(t / returnDuration));
            cardRect.anchoredPosition = Vector2.Lerp(start, originAnchoredPosition, eased);
            yield return null;
        }

        cardRect.anchoredPosition = originAnchoredPosition;
        returnRoutine = null;
    }
}
