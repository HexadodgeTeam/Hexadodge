using System.Collections.Generic;
using UnityEngine;

public class SkillIconsUI : MonoBehaviour
{
    [SerializeField] private SkillIcon skillIconPrefab;
    
    private readonly Dictionary<SkillDataInstance, SkillIcon> _skillIcons = new();

    public void Init(List<SkillDataInstance> skills)
    {
        foreach (SkillDataInstance skill in skills)
        {
            SkillIcon icon = Instantiate(skillIconPrefab, transform);
            icon.Init(skill);
            _skillIcons.Add(skill, icon);
        }
    }

    public void Init(List<SkillData> skills)
    {
        foreach (SkillData skill in skills)
        {
            SkillIcon icon = Instantiate(skillIconPrefab, transform);
            SkillDataInstance skillInstance = skill.Instance();
            icon.Init(skillInstance);
            _skillIcons.Add(skillInstance, icon);
        }
    }

    public void SetProgress01(SkillDataInstance skill, float progress01)
    {
        _skillIcons[skill].SetProgress01(progress01);
    }
    
    public void OnUse(SkillDataInstance skill)
    {
        _skillIcons[skill].OnUse();
    }
}
