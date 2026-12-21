using System.Collections.Generic;
using UnityEngine;

public class Game : MonoBehaviour
{
    private static readonly int Attack = Animator.StringToHash("Attack");
    
    private const int MaxFrameRate = 60;
    
    public static Game Instance { get; private set; }
    
    public static float TimeScale { private get; set; }
    public static float ScaledTime { get; private set; }
    public static float DeltaTime => Time.deltaTime * TimeScale;
    public bool IsInFight { get; private set; }
    
    [Header("References")]
    [SerializeField] private Player player;
    [SerializeField] private FillManager fill;
    [SerializeField] private AbstractFight fight;
    [SerializeField] private GameObject background;
    [SerializeField] private SubmitRunFonction subRun;
    
    private readonly List<SkillDataInstance> _skillInstances = new();
    
    private void Awake()
    {
        TimeScale = 1f;
        ScaledTime = 0f;
        Instance = this;
        
        QualitySettings.vSyncCount = -1;
        Application.targetFrameRate = MaxFrameRate;
        
        if (FightDataTransfer.Instance) SetFight(FightDataTransfer.Instance.fightData);
        else StartFight();
        
        RefreshSkills();
        
        fight.Init(PlayerState.Instance.gameData.fight);
    }

    private void FixedUpdate()
    {
        ScaledTime += DeltaTime;
    }

    public void RefreshSkills()
    {
        foreach (SkillDataInstance skill in _skillInstances)
        {
            skill.Clear();
        }
        
        _skillInstances.Clear();

        foreach (SkillData skill in PlayerState.Instance.EquippedSkills)
        {
            _skillInstances.Add(skill.Instance());
        }

        fill.Init(_skillInstances);
    }

    public void SetColor(Color color, Gradient gradient)
    {
        player.UpdateColor(color);
        fight.SetAttackColor(color);
        FillGrid.Instance.SetGradient(gradient);
        UIManager.Instance.SetColor(color);
    }

    public void OnLevelReached(int skillIndex)
    {
        fight.RefreshAttackPreview(skillIndex);
    }

    public bool TryAttack()
    {
        if (!fill.HasSkill)
        {
            UIManager.Instance.OnPowerlessAttack();
            return false;
        }
        
        int skillIndex = fill.GetSkillIndex();
        bool attacked = fight.TryAttack(skillIndex);
        
        if (!attacked) return false;
        
        foreach (SkillDataInstance skill in _skillInstances)
        {
            skill.OnAttack(skillIndex);
        }
        fill.OnAttack();
        if (subRun) subRun.stockPallierSkill(skillIndex);
        if (SoundManager.Instance) SoundManager.Instance.PlaySound("Swipe&Punch");
        PlayerState.Instance.gameData.vibrations.playerAttack.Vibrate();
        
        player.TriggerAnim(Attack);
        
        return true;
    }

    public void OnPhaseEnd()
    {
        foreach (SkillDataInstance skill in _skillInstances)
        {
            skill.OnPhaseEnd();
        }
    }

    public void OnFightEnd()
    {
        foreach (SkillDataInstance skill in _skillInstances)
        {
            skill.OnFightEnd();
        }
    }

    public void SetFight(FightData fightData)
    {
        if (fightData.backgroundPrefab)
        {
            Destroy(background);
            background = Instantiate(fightData.backgroundPrefab, transform);
        }
        
        fight.SetFight(fightData);
        player.InitPaintAction();
        PlayerState.Instance.SetLevel(fightData.id);
        UIManager.Instance.phaseSeparatorUI.SetSeparators(fightData.levels);
        UIManager.Instance.enemyHealthFillAnimation.ResetFillTarget();
        UIManager.Instance.SetDefeatScreenRewardButtons(PlayerState.Instance.UpcomingSkills.Count == 0, fightData.isFirstFight);
        
        // TP player to spawn position.
        player.Teleport(fightData.playerSpawnPoint);
        
        StartFight();
    }

    public FightData GetFight()
    {
        return fight.GetFight();
    }

    public void SetPopUpActive(int value) => SetPopUp(value, true);
    public void SetPopUpInactive(int value) => SetPopUp(value, false);

    private static void SetPopUp(int value, bool active)
    {
        UIManager.Instance.SetPopUpActive(value, active);
    }

    private void StartFight()
    {
        IsInFight = true;
        FillGrid.Instance.Active = true;
        player.FillRangeAnimation = 0f;
        player.SmoothRangeMultiplier(1f, 0.8f, false);
    }
    
    public void WinFight()
    {
        IsInFight = false;
        fight.WinFight();
    }

    public void SetTransfer()
    {
        fight.SetTransfer();
    }

    public void ResetTime()
    {
        TimeScale = 1f;
        ScaledTime = 0f;
        Time.timeScale = 1f;
    }
}
