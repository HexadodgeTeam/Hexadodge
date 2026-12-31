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
        if (data.gridPrefab) FillGrid.Instance.SetGrid(data.gridPrefab, data.gridFillCount);
        if (!Mathf.Approximately(data.healthUiY, -1)) UIManager.Instance.healthUI.SetPosY(data.healthUiY);
        
        UIManager.Instance.OnFightStart();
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

    public override FightData GetFight()
    {
        return data;
    }

    private IEnumerator SetFightCoroutine()
    {
        yield return new WaitForSeconds(data.enemy.transitionDuration - 1f);
        
        UIManager.Instance.SetTerrainTransition();
        
        yield return new WaitForSeconds(1f);

        Game.Instance.SetFight(data.nextFight);
    }

    public override void WinFight()
    {
        _fightInstance.End();
        subRun.subRun();
        EarnRewards();
        enemy.TriggerAnim(Death);
        player.TriggerAnim(Victory);
        UIManager.Instance.OnFightEnd();
        
        if (data.nextFight) // Won not-final fight.
        {
            LevelLeaderboard.OnLevelStart(data.nextFight.title);
            StartCoroutine(SetFightCoroutine());
        }
        else // Won whole fight series.
        {
            onWin.Invoke();
            
            // Set selected level to next series.
            int lvl = PlayerState.Instance.GetLevel();
            if (lvl != LevelSelection.LastLevel)
            {
                PlayerState.Instance.SetLevel(lvl + 1);
            }
            
            UIManager.Instance.SetRewards(PlayerState.Instance.UpcomingSkills);
            UIManager.Instance.WinSeries();
        }
    }

    private void EarnRewards()
    {
        SaveData.FightSaveData fightSaveData = PlayerState.Instance.Fights[data];
        
        float beatTime = UIManager.Instance._timer;
        bool newRecord = !fightSaveData.beaten || beatTime < fightSaveData.beatTime;
        UIManager.Instance.AddLevelTimer(UIManager.Instance._timer, data, newRecord);
        
        if (newRecord)
            fightSaveData.beatTime = beatTime;

        if (!fightSaveData.beaten)
        {
            foreach (SkillData skill in data.skillRewards)
            {
                PlayerState.Instance.UpcomingSkills.Add(skill);
            }

            foreach (FightData fight in data.fightUnlocks)
            {
                PlayerState.Instance.Fights[fight].unlocked = true;
            }
        
            fightSaveData.beaten = true;
        }
        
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