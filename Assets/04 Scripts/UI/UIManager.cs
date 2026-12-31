using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    private static readonly int Hit = Animator.StringToHash("Hit");
    private static readonly int Heal = Animator.StringToHash("Heal");
    public static UIManager Instance { get; private set; }
    
    [Header("Parameters")]
    [SerializeField] private string mainMenuScene = "MainMenu";
    [SerializeField] private float winDelay = 1.5f;
    [SerializeField] private float noAttackHintTime = 5f;
    
    [Header("References")]
    [SerializeField] private Animator hitAnimator;
    [SerializeField] private BorderFill border;
    [SerializeField] private GameObject[] fillPopUps;
    [SerializeField] private TMP_Text levelTitle;
    [SerializeField] private Transform arenaMaskParent;
    [SerializeField] private ArenaBorder arenaMask;
    [SerializeField] private TMP_Text timerDisplay;
    [SerializeField] private GameOverPanel winGamePanel;
    [SerializeField] private GameOverPanel loseGamePanel;
    [SerializeField] private ChronoGroupUI chronoGroupUI;
    [SerializeField] private GameObject rewardsContainer;
    [SerializeField] private SkillIconsUI skillRewards;
    [SerializeField] private TMP_Text defeatScreenLevelTitle;
    [SerializeField] private GameObject restartButtons;
    [SerializeField] private GameObject restartSeriesButton;
    [SerializeField] private GameObject terrainTransitionPrefab;
    [SerializeField] private float terrainTransitionLifetime = 2f;

    public HealthUI healthUI;
    public SliderUI fillUI;
    public SliderUI enemyHealthUI;
    public SliderUI defeatScreenEnemyHealthUI;
    public TMP_Text enemyHealthTextUI;
    public SkillIconsUI skillIconsUI;
    public EnemyHealthPreviewUI enemyHealthPreviewUI;
    public FillAnimation enemyHealthFillAnimation;
    public PhaseSeparatorUI phaseSeparatorUI;

    private Color _currentColor;
    private Coroutine _winCoroutine;
    private float _noAttackTimer = -1f;
    public float _timer = 0f;
    private bool _isTimerRunning = false;
    private bool _isSwitchingToMainMenu;
    
    [Header("Events")]
    [SerializeField] private UnityEvent onWin;
    [SerializeField] private UnityEvent attackEvent;
    [SerializeField] private UnityEvent onNoAttackHint;
    [SerializeField] private UnityEvent noAttackStupid;
    [SerializeField] private UnityEvent terrainTransition;

    private void Awake()
    {
        Instance = this;
    }
    
    private void Start()
    {
        _timer = 0f;
    }

    private void Update()
    {
        if (_isTimerRunning)
        {
            _timer += Time.deltaTime;

            timerDisplay.text = _timer.FormatToTimer();
        }

        if (_noAttackTimer >= 0f)
        {
            _noAttackTimer += Time.deltaTime;

            if (_noAttackTimer >= noAttackHintTime)
            {
                onNoAttackHint.Invoke();
                _noAttackTimer = -1f;
            }
        }
    }

    public void OnFightStart()
    {
        _timer = 0f;
        _isTimerRunning = true;
    }

    public void OnFightEnd()
    {
        _isTimerRunning = false;
    }

    public void AddLevelTimer(float time, FightData fightData, bool newRecord)
    {
        string title = fightData.title;
        chronoGroupUI.AddLevelTimer(time, title, newRecord);
    }

    public void SetRewards(List<SkillData> rewards)
    {
        if (rewards.Count <= 0)
        {
            rewardsContainer.gameObject.SetActive(false);
        }
        else
        {
            skillRewards.Init(rewards);
        }
    }
    
    public void WinSeries()
    {
        if (_winCoroutine != null) return;
        
        onWin.Invoke();
        _winCoroutine = StartCoroutine(WinSeriesCoroutine());
    }

    private IEnumerator WinSeriesCoroutine()
    {
        yield return new WaitForSeconds(winDelay);
        winGamePanel.Display(true);
    }
    
    public void Lose(Player player, Bullet bullet)
    {
        OnFightEnd();
        StartCoroutine(loseGamePanel.DieRoutine(player, bullet));
    }
    
    public void OnHit() => hitAnimator.SetTrigger(Hit);
    public void OnHeal() => hitAnimator.SetTrigger(Heal);

    public void SwitchToMainMenu()
    {
        if (_isSwitchingToMainMenu) return;
        _isSwitchingToMainMenu = true;

        StartCoroutine(SwitchToMainMenuAfterDelay(1f));
    }

    private IEnumerator SwitchToMainMenuAfterDelay(float delay)
    {
        AsyncOperation load = SceneManager.LoadSceneAsync(mainMenuScene);

        if (load == null) yield break;
        
        load.allowSceneActivation = false;

        yield return new WaitForSecondsRealtime(delay);

        Game.Instance.ResetTime();
        load.allowSceneActivation = true; // Load main menu whenever ready.
    }
    
    public void SetThresholdIndicators(float[] fractions, float[] offsets)
    {
        border.SetThresholdIndicators(fractions, offsets);
    }

    public void SetPopUpActive(int index, bool active)
    {
        fillPopUps[index].gameObject.SetActive(active);
    }

    public void SetLevelTitle(string title)
    {
        levelTitle.text = title;
        defeatScreenLevelTitle.text = title;
    }

    public void OnMaxLevelReached()
    {
        _noAttackTimer = 0f;
    }
    
    public void OnAttack()
    {
        _noAttackTimer = -1f;
        attackEvent.Invoke();
    }

    public void OnPowerlessAttack()
    {
        noAttackStupid.Invoke();
    }

    public void SetArenaMask(ArenaBorder borderPrefab)
    {
        if (arenaMask) Destroy(arenaMask.gameObject);
        arenaMask = Instantiate(borderPrefab, arenaMaskParent);
        fillUI = arenaMask.sliderUI;
        fillUI.SetColor(_currentColor);
    }

    public void SetColor(Color color)
    {
        _currentColor = color;
        fillUI.SetColor(color);
    }

    public void RestartFight()
    {
        FightDataTransfer.Instance.SetData(Game.Instance.GetFight());
        RestartScene();
    }

    public void RestartSeries()
    {
        RestartScene();
    }

    public void SetDefeatScreenRewardButtons(bool value, bool isFirstFight)
    {
        restartButtons.gameObject.SetActive(value);
        restartSeriesButton.gameObject.SetActive(!isFirstFight);
    }

    public void SetTerrainTransition()
    {
        if (terrainTransitionPrefab)
        {
            GameObject terrainTransitionObj = Instantiate(terrainTransitionPrefab);
            Destroy(terrainTransitionObj, terrainTransitionLifetime);
        }
        
        terrainTransition.Invoke();
    }

    private void RestartScene()
    {
        Time.timeScale = 1f;
        Game.TimeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
