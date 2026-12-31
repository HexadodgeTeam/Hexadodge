using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameScene = "Game";
    [SerializeField] private float launchGameDelay = 1f;
    [SerializeField] private float slideTolerance = 0.5f;
    [SerializeField] private FightData tutorialFight;
    [SerializeField] private GameObject setPseudo;
    [SerializeField] private SkillRewardMenu skillRewardMenu;
    [SerializeField] private LevelSelection levelSelection;
    [SerializeField] private TextMeshProUGUI sensitivityText;
    [SerializeField] private UnityEvent playEvent;

    private Coroutine _startFightCoroutine;

    private void Awake()
    {
        QualitySettings.vSyncCount = -1;
        Application.targetFrameRate = Game.MaxFrameRate;
    }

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

    public void StartFight()
    {
        _startFightCoroutine = StartCoroutine(StartFightCoroutine());
    }

    public void StartFightInstant()
    {
        playEvent.Invoke();
    }

    public void OnSwipe()
    {
        if (_startFightCoroutine != null)
        {
            StopCoroutine(_startFightCoroutine);
        }
    }

    private IEnumerator StartFightCoroutine()
    {
        yield return new WaitForSeconds(slideTolerance);
        
        playEvent.Invoke();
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
        PlayerState.SetSensitivity(value);
    }
}
