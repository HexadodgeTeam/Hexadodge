using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillRewardMenu : MonoBehaviour
{
    [SerializeField] private string conditionPrefix = "Level ";

    [Header("UI Elements")]
    [SerializeField] private Button nextButton;
    [SerializeField] private Button equipButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private GameObject revealButton;
    [SerializeField] private Image skillIcon;
    [SerializeField] private Image rarityIcon;
    [SerializeField] private Image conditionIcon;
    [SerializeField] private TMP_Text nameField;
    [SerializeField] private TMP_Text conditionField;
    [SerializeField] private TMP_Text rarityField;
    [SerializeField] private TMP_Text descriptionField;
    [SerializeField] private GameObject descriptionPanel;
    [SerializeField] private Animator animator;
    [SerializeField] private InventoryWheel _inventoryWheel;
    [SerializeField] private Button skipButton;
    [SerializeField] private float[] commonTimeSkips;
    [SerializeField] private float[] rareTimeSkips;
    [SerializeField] private float[] legendaryTimeSkips;
    [SerializeField] private LevelSelection levelSelection;

    private SkillData _data;

    private void LoadReward(SkillData skillData)
    {
        nameField.text = skillData.Name;
        skillIcon.sprite = skillData.Icon;
        conditionField.text = $"{conditionPrefix}{skillData.level}";
        rarityField.text = skillData.rarity.ToString();
        descriptionField.text = skillData.Description;
        _data = skillData;
        conditionIcon.sprite = _inventoryWheel.conditionSprite[(int)skillData.conditionOnlyVisual];
        rarityIcon.sprite = _inventoryWheel.rarityForDescription[(int)skillData.rarity];
    }

    public void Skip()
    {
        float[] timeSkips = GetRarityTimeSkips(_data.rarity);

        foreach (float skip in timeSkips)
        {
            if (GetAnimatorTime() < skip)
            {
                SetAnimatorTime(skip);
                break;
            }
        }
    }

    public void HideSkip()
    {
        skipButton.gameObject.SetActive(false);
    }

    public void Open()
    {
        levelSelection.canInteract = false;
        gameObject.SetActive(true);
        equipButton.gameObject.SetActive(false);
        closeButton.gameObject.SetActive(false);

        NextReward();
    }

    public void Reveal()
    {
        animator.SetTrigger(_data.rarity switch
        {
            Rarity.Rare => "Rare",
            Rarity.Legendary => "Legendary",
            _ => "Commun"
        });
        SetSkillVisibility(true);
        PlayerState.Instance.ObtainedSkills.Add(PlayerState.Instance.UpcomingSkills[0]);
        PlayerState.Instance.UpcomingSkills.RemoveAt(0);
        PlayerState.Instance.SaveData();
        skipButton.gameObject.SetActive(true);

        if (PlayerState.Instance.UpcomingSkills.Count > 0)
        {
            nextButton.gameObject.SetActive(true);
        }
        else
        {
            equipButton.gameObject.SetActive(true);
            closeButton.gameObject.SetActive(true);
        }
    }

    public void NextReward()
    {
        SetSkillVisibility(false);
        LoadReward(PlayerState.Instance.UpcomingSkills[0]);
        revealButton.SetActive(true);

        nextButton.gameObject.SetActive(false);
    }

    private void SetSkillVisibility(bool visible)
    {
        skillIcon.gameObject.SetActive(visible);
        descriptionPanel.SetActive(visible);
    }

    public void Close()
    {
        levelSelection.canInteract = true;
        gameObject.SetActive(false);
    }

    private float[] GetRarityTimeSkips(Rarity rarity)
    {
        return rarity switch
        {
            Rarity.Neutral => commonTimeSkips,
            Rarity.Common => commonTimeSkips,
            Rarity.Rare => rareTimeSkips,
            Rarity.Legendary => legendaryTimeSkips,
            _ => throw new ArgumentOutOfRangeException(nameof(rarity), rarity, null)
        };
    }

    private float GetAnimatorNormalizedTime()
    {
        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
        return state.loop
            ? Mathf.Repeat(state.normalizedTime, 1f)
            : Mathf.Clamp01(state.normalizedTime);
    }

    private float GetAnimatorTime()
    {
        return GetAnimatorNormalizedTime() * animator.GetCurrentAnimatorStateInfo(0).length;
    }

    private void SetAnimatorNormalizedTime(float normalizedTime)
    {
        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
        animator.Play(state.fullPathHash, 0, normalizedTime);
        animator.Update(0f);
    }

    private void SetAnimatorTime(float seconds)
    {
        float length = animator.GetCurrentAnimatorStateInfo(0).length;
        if (length > 0f)
            SetAnimatorNormalizedTime(seconds / length);
    }
}