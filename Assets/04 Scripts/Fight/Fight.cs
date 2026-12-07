using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Fight : AbstractFight
{
    private static readonly int Death = Animator.StringToHash("SwitchPhase");
    private static readonly int Victory = Animator.StringToHash("Victory");
    
    [Header("Parameters")]
    [SerializeField] public FightData data;
    [SerializeField] private GameObject arena;
    [SerializeField] private SubmitRunFonction subRun;
    [SerializeField] private UnityEvent onWin;
    
    private FightDataInstance _fightInstance;

    private void Start()
    {
        Init();
    }

    private void Init()
    {
        _fightInstance = data.Instance(enemy.TriggerAnim, bulletSpawner.SpawnBullet, enemy.MatPaint);
        enemy.Init(data.enemy);
        UIManager.Instance.SetLevelTitle(data.title);
        if (data.arenaPrefab)
        {
            Destroy(arena);
            arena = Instantiate(data.arenaPrefab, transform);
        }
        if (data.borderPrefab) UIManager.Instance.SetArenaMask(data.borderPrefab);
        if (!Mathf.Approximately(data.healthUiY, -1)) UIManager.Instance.healthUI.SetPosY(data.healthUiY);
    }

    private void Update()
    {
        if (!Game.Instance.IsInFight) return;
        
        _fightInstance.Tick(enemy.HealthRatio);
    }

    public override void SetFight(FightData fightData)
    {
        data = fightData;
        Init();
    }

    private IEnumerator SetFightCoroutine()
    {
        yield return new WaitForSeconds(data.enemy.transitionDuration);

        Game.Instance.SetFight(data.nextFight);
    }

    public override void WinFight()
    {
        _fightInstance.End();
        subRun.subRun();
        EarnRewards();
        enemy.TriggerAnim(Death);
        player.TriggerAnim(Victory);
        
        if (data.nextFight)
        {
            LevelLeaderboard.OnLevelStart(data.nextFight.title);
            StartCoroutine(SetFightCoroutine());
        }
        else
        {
            onWin.Invoke();
            UIManager.Instance.Win();
        }
    }

    private void EarnRewards()
    {
        if (PlayerState.Instance.Fights[data].beaten) return;
        
        foreach (SkillData skill in data.skillRewards)
        {
            PlayerState.Instance.UpcomingSkills.Add(skill);
        }

        foreach (FightData fight in data.fightUnlocks)
        {
            PlayerState.Instance.Fights[fight].unlocked = true;
        }
        
        PlayerState.Instance.Fights[data].beaten = true;
        PlayerState.Instance.SaveData();
    }

    public override void SetTransfer()
    {
        FightDataTransfer.Instance.SetData(data);
    }

    private void OnDrawGizmos()
    {
        data?.OnDrawGizmos();
    }
}