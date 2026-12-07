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
    
    public void Init(List<SkillDataInstance> skills)
    {
        _skills = skills;
    }
    
    private void Start()
    {
        UIManager.Instance.SetThresholdIndicators(skillFractions);
        grid.OnFillUpdated = SetFillFraction;
        
        foreach (SkillDataInstance skill in _skills)
        {
            skill.OnLevelReached(CurrentSkillIndex);
        }
    }
    
    private void SetFillFraction(float fraction)
    {
        while (CurrentSkillIndex + 1 < skillFractions.Length && fraction >= skillFractions[CurrentSkillIndex + 1])
        {
            CurrentSkillIndex++;
            foreach (SkillDataInstance skill in _skills)
            {
                skill.OnLevelReached(CurrentSkillIndex);
            }

            if (CurrentSkillIndex + 1 == skillFractions.Length)
            {
                UIManager.Instance.OnMaxLevelReached();
            }
        }

        UIManager.Instance.fillUI.SetFraction(fraction);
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
}
