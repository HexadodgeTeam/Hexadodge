using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "S_Name", menuName = "Scriptable Objects/Skills/Skill")]
public class SkillData : ScriptableObject
{
    [Tooltip("Id de la compétence. Doit être unique, et correspondre à son emplacement dans la GameData.")]
    public int ID;

    public string Name;
    [TextArea] public string Description;
    public Sprite Icon;
    public string lore;
    public Rarity rarity;
    public ConditionOnlyVisual conditionOnlyVisual;

    [Tooltip("Palier de la compétence (commence à 1 pour le premier palier).\n" +
             "Si 0, est actif en continu.")]
    public int level;

    [Tooltip("Effets de la compétence.")]
    public SkillEffect[] effects;

    public SkillDataInstance Instance() => new(this);
}

public class SkillDataInstance
{
    public readonly SkillData Data;
    private readonly SkillEffectInstance[] _effects;
    
    public SkillDataInstance(SkillData data)
    {
        Data = data;
        
        if (data.effects != null)
        {
            _effects = new SkillEffectInstance[data.effects.Length];

            for (int i = 0; i < data.effects.Length; i++)
            {
                _effects[i] = data.effects[i].Instance();
            }
        }
    }

    public void OnLevelReached(int levelFrom0)
    {
        if (levelFrom0 + 1 == Data.level)
        {
            foreach (SkillEffectInstance effect in _effects)
            {
                effect.OnLevelReached();
            }
        }
    }

    public void OnAttack(int levelFrom0)
    {
        if (levelFrom0 + 1 >= Data.level)
        {
            foreach (SkillEffectInstance effect in _effects)
            {
                effect.OnAttack();
            }
            
            UIManager.Instance.skillIconsUI.OnUse(this);
        }
    }

    public void Clear()
    {
        foreach (SkillEffectInstance skill in _effects)
        {
            skill.Clear();
        }
    }

    public void OnPhaseEnd()
    {
        foreach (SkillEffectInstance skill in _effects)
        {
            skill.OnPhaseEnd();
        }
    }

    public void OnFightEnd()
    {
        foreach (SkillEffectInstance skill in _effects)
        {
            skill.OnFightEnd();
        }
    }
}

public enum ConditionOnlyVisual
{
    SwitchPhase = 0,
    Pallier_01 = 1,
    Pallier_02 = 2,
    Pallier_03 = 3,
    Die = 4,
    TakeDammage = 5,
    Passif = 6
    
    
}

public enum Rarity
{
    Neutre = 0,
    Commun = 1,
    Rare = 2,
    Légendaire = 3
}