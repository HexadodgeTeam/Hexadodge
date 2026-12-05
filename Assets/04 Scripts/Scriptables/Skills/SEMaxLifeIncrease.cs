using UnityEngine;

[CreateAssetMenu(fileName = "SE_MLI_Name", menuName = "Scriptable Objects/Skills/Effects/Max Life Increase")]
public class SEMaxLifeIncrease : SkillEffect
{
    public int increase = 1;
    
    public override SkillEffectInstance Instance() => new SEMaxLifeIncreaseInstance(this);
}

public class SEMaxLifeIncreaseInstance : SkillEffectInstance<SEMaxLifeIncrease>
{
    public SEMaxLifeIncreaseInstance(SEMaxLifeIncrease data) : base(data)
    {
        SkillManager.Instance.IncreaseMaxHealth(data.increase);
    }

    public override void Clear()
    {
        SkillManager.Instance.ResetMaxHealth();
    }
}