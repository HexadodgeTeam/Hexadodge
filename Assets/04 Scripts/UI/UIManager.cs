using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    private static readonly int Hit = Animator.StringToHash("Hit");
    public static UIManager Instance { get; private set; }
    
    [Header("Parameters")]
    [SerializeField] private string mainMenuScene = "MainMenu";
    [SerializeField] private float winDelay = 1.5f;
    [SerializeField] private float noAttackHintTime = 5f;
    
    [Header("References")]
    [SerializeField] private GameObject stick;
    [SerializeField] private TMP_Dropdown controlTypeDropdown;
    [SerializeField] private Animator hitAnimator;
    [SerializeField] private BorderFill border;
    [SerializeField] private GameObject[] fillPopUps;
    [SerializeField] private TMP_Text levelTitle;
    [SerializeField] private Transform arenaMaskParent;
    [SerializeField] private ArenaBorder arenaMask;
    [SerializeField] private TMP_Text timerDisplay;
    [SerializeField] private GameOverPanel winGamePanel;
    [SerializeField] private GameOverPanel loseGamePanel;

    public HealthUI healthUI;
    public SliderUI fillUI;
    public SliderUI enemyHealthUI;

    private Color _currentColor;
    public float _timer = 0f;
    private Coroutine _winCoroutine;
    private float _noAttackTimer = -1f;
    
    [Header("Events")]
    [SerializeField] private UnityEvent onWin;
    [SerializeField] private UnityEvent attackEvent;
    [SerializeField] private UnityEvent onNoAttackHint;
    [SerializeField] private UnityEvent noAttackStupid;

    private void Awake()
    {
        Instance = this;
    }
    
    private void Start()
    {
        RefreshControlType();
        _timer = 0f;
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        
        int minutes = Mathf.FloorToInt(_timer / 60f);
        int seconds = Mathf.FloorToInt(_timer - minutes * 60);

        timerDisplay.text = $"{minutes:00}:{seconds:00}";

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

    public void Win()
    {
        if (_winCoroutine != null) return;
        
        onWin.Invoke();
        _winCoroutine = StartCoroutine(WinCoroutine());
    }

    private IEnumerator WinCoroutine()
    {
        yield return new WaitForSeconds(winDelay);
        winGamePanel.Display(true);
    }
    
    public void Lose(Player player, Bullet bullet)
    {
        StartCoroutine(loseGamePanel.DieRoutine(player, bullet));
    }

    public void SetControlType(int value)
    {
        PlayerPrefs.SetInt("ControlType", value);
        
        RefreshControlType();
    }
    
    public void OnHit() => hitAnimator.SetTrigger(Hit);

    private void RefreshControlType()
    {
        int controlType = PlayerPrefs.GetInt("ControlType");
        bool classic = controlType == (int)Control.Type.Classic;

        stick.SetActive(classic);
        Game.Instance.ChangeControlType(controlType);
        controlTypeDropdown.value = controlType;
    }

    public void SwitchToMainMenu()
    {
        StartCoroutine(SwitchAfterDelay(1f));
    }

    IEnumerator SwitchAfterDelay(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);

        Game.Instance.ResetTime();
        SceneManager.LoadScene(mainMenuScene);
    }
    
    public void SetThresholdIndicators(float[] fractions)
    {
        border.SetThresholdIndicators(fractions);
    }

    public void SetPopUpActive(int index, bool active)
    {
        fillPopUps[index].gameObject.SetActive(active);
    }

    public void SetLevelTitle(string title)
    {
        levelTitle.text = title;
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
}
