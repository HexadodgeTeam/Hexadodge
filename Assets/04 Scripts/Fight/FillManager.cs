using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class FillManager : MonoBehaviour
{
    private const int NoSkill = -1;
    
    [Header("Parameters")]
    [SerializeField] private float[] skillFractions;
    [SerializeField] private UnityEvent[] skillUnlockedEvents;

    [Header("References")]
    [SerializeField] private FillGrid grid;
    
    private int _currentSkillIndex = NoSkill;
    private List<SkillDataInstance> _skills;

    public bool HasSkill => _currentSkillIndex != NoSkill;
    private int CurrentSkillIndex
    {
        get => _currentSkillIndex;
        set
        {
            _currentSkillIndex = value;
            if (HasSkill && _currentSkillIndex < skillUnlockedEvents.Length)
                skillUnlockedEvents[_currentSkillIndex].Invoke();
        }
    }

    public float[] SkillFractionsOffset { get; private set; } = new float[3];

    public void Init(List<SkillDataInstance> skills)
    {
        _skills = skills;
    }
    
    private void Start()
    {
        UIManager.Instance.SetThresholdIndicators(skillFractions, SkillFractionsOffset);
        grid.OnFillUpdated = SetFillFraction;
        
        foreach (SkillDataInstance skill in _skills)
        {
            skill.OnLevelReached(CurrentSkillIndex);
        }
        Game.Instance.OnLevelReached(CurrentSkillIndex);
        UIManager.Instance.skillIconsUI.Init(_skills);
    }
    
    private void SetFillFraction(float fillProgress)
    {
        foreach (SkillDataInstance skill in _skills)
        {
            float progress01 = skill.Data.level == 0 ? 1f : fillProgress / GetLevel(skill.Data.level - 1);
            
            UIManager.Instance.skillIconsUI.SetProgress01(skill, progress01);
        }
        
        while (CurrentSkillIndex + 1 < skillFractions.Length && fillProgress >= GetLevel(CurrentSkillIndex + 1))
        {
            CurrentSkillIndex++;
            foreach (SkillDataInstance skill in _skills)
            {
                skill.OnLevelReached(CurrentSkillIndex);
            }
            Game.Instance.OnLevelReached(CurrentSkillIndex);
            AndroidVibration.Vibrate(100, 0.4f + CurrentSkillIndex / 10f);
            Handheld.Vibrate();

            if (CurrentSkillIndex + 1 == skillFractions.Length)
            {
                UIManager.Instance.OnMaxLevelReached();
            }
        }

        UIManager.Instance.fillUI.SetFraction(fillProgress);
    }

    public int GetSkillIndex()
    {
        return CurrentSkillIndex;
    }

    public void OnAttack()
    {
        grid.Empty(); // Empty grid.
        CurrentSkillIndex = NoSkill; // Reset skill index.
    }

    private float GetLevel(int i)
    {
        return skillFractions[i] + SkillFractionsOffset[i];
    }

    public void ResetOffset()
    {
        for (int i = 0; i < SkillFractionsOffset.Length; i++)
        {
            SkillFractionsOffset[i] = 0f;
        }
    }
}
