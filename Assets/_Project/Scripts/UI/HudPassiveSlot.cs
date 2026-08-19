using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HudPassiveSlot : MonoBehaviour
{
    [SerializeField] Image iconImg;
    [SerializeField] Image borderImg;
    [SerializeField] Image fillOverlayImg;
    [SerializeField] TMP_Text valueText;

    PassiveHudController controller;
    PassiveSkill boundSkill;
    WaitForSeconds updateDelay;

    public bool IsEmpty => boundSkill == null;

    public void SetUp(PassiveHudController controller)
    {
        this.controller = controller;
        iconImg.enabled = false;
        borderImg.color = Color.white;

        if (fillOverlayImg != null) fillOverlayImg.enabled = false;
        if (valueText != null) valueText.enabled = false;
        updateDelay = new WaitForSeconds(0.2f);
    }

    IEnumerator UpdateRoutine()
    {
        while (boundSkill != null)
        {
            UpdateHudStatus();

            yield return updateDelay;
        }
    }

    void UpdateHudStatus()
    {
        bool showProgress = boundSkill.ShowHudProgress;

        if (fillOverlayImg != null)
        {
            fillOverlayImg.enabled = showProgress;
            if (showProgress)
                fillOverlayImg.fillAmount = boundSkill.HudProgressNormalized;
        }

        if (valueText != null)
        {
            valueText.enabled = showProgress;
            if (showProgress)
                valueText.text = boundSkill.HudValueText;
        }
    }

    public void OpenDetails() => controller.OpenDetails(boundSkill);

    public void SetData(PassiveSkill skill)
    {
        boundSkill = skill;
        iconImg.enabled = true;
        iconImg.sprite = skill.Data.Icon;

        Color tierColor = ColorUtility.GetColor(skill.Data.Tier);
        borderImg.color = tierColor;

        if (boundSkill.ShowHudProgress)
            StartCoroutine(UpdateRoutine());
    }

    public void Clear()
    {
        boundSkill = null;
        iconImg.enabled = false;
        borderImg.color = Color.white;
        if (fillOverlayImg != null) fillOverlayImg.enabled = false;
        if (valueText != null) valueText.enabled = false;
    }
}
