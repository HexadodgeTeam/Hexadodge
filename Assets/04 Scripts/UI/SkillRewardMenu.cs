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
    [SerializeField] private TMP_Text conditionField;
    [SerializeField] private TMP_Text rarityField;
    [SerializeField] private TMP_Text descriptionField;
    [SerializeField] private GameObject descriptionPanel;
    [SerializeField] private Animator animator;
    [SerializeField] private InventoryWheel _inventoryWheel;
    private SkillData _data;
    
    private void LoadReward(SkillData skillData)
    {
        skillIcon.sprite = skillData.Icon;
        conditionField.text = $"{conditionPrefix}{skillData.level}";
        rarityField.text = skillData.rarity.ToString();
        descriptionField.text = skillData.Description;
        _data = skillData;
        conditionIcon.sprite = _inventoryWheel.conditionSprite[(int)skillData.conditionOnlyVisual];
        rarityIcon.sprite = _inventoryWheel.rarityForDescription[(int)skillData.rarity] ;
    }
    
    public void Open()
    {
        gameObject.SetActive(true);
        equipButton.gameObject.SetActive(false);
        closeButton.gameObject.SetActive(false);
        
        NextReward();
    }

    public void Reveal()
    {
        animator.SetTrigger(_data.rarity switch
        {
            Rarity.Commun => "Commun",
            Rarity.Rare => "Rare",
            Rarity.Légendaire => "Legendary",
            _ => "Commun"
        });
        SetSkillVisibility(true);
        PlayerState.Instance.ObtainedSkills.Add(PlayerState.Instance.UpcomingSkills[0]);
        PlayerState.Instance.UpcomingSkills.RemoveAt(0);
        PlayerState.Instance.SaveData();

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
        gameObject.SetActive(false);
    }
}
