using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameScene = "Game";
    [SerializeField] private float launchGameDelay = 1f;
    [SerializeField] private FightData tutorialFight;
    [SerializeField] private GameObject setPseudo;
    [SerializeField] private SkillRewardMenu skillRewardMenu;
    [SerializeField] private LevelSelection levelSelection;
    [SerializeField] private TextMeshProUGUI sensitivityText;
    
    private async void Start()
    {
        try
        {
            await PlayerIdentity.Init();
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            return;
        }

        if (this == null) return;

        string playerName = PlayerIdentity.GetPseudo();
        if (playerName == "Joueur" || playerName == "")
        {
            setPseudo.SetActive(true);
            levelSelection.canInteract = false;
        }
        
        HandleSkillRewards();
    }

    private void HandleSkillRewards()
    {
        if (PlayerState.Instance.UpcomingSkills.Count <= 0) return;
        
        skillRewardMenu.Open();
    }

    public void SwitchToGame()
    {
        PlayerState.Instance.SetAccentColor(FightDataTransfer.Instance.fightData.FirstColor);
        StartCoroutine(LaunchGame());
    }

    private IEnumerator LaunchGame()
    {
        yield return new WaitForSeconds(launchGameDelay);
        
        SceneManager.LoadScene(gameScene);
    }

    public void LoadFullSave()
    {
        PlayerState.Instance.LoadFullSave();
    }

    public void ResetSave()
    {
        PlayerState.Instance.ResetData();
    }
    
    public void SetControlType(int value)
    {
        PlayerPrefs.SetInt("ControlType", value);
    }
    
    public void UpdateSensitivity(float value)
    {
        PlayerPrefs.SetFloat("Sensitivity", value);
        if (sensitivityText) sensitivityText.text = "Sensitivity: " + value.ToString("0.00");
        PlayerInputHandler.PlayerSensitivity = value;
    }
}
