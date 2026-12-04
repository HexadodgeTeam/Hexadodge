using UnityEngine;

[CreateAssetMenu(fileName = "SE_MLI_Name", menuName = "Scriptable Objects/Skills/Effects/Max Life Increase")]
public class SEMaxLifeIncrease : SkillEffect
{
    public override SkillEffectInstance Instance() => new SEMaxLifeIncreaseInstance(this);
}

public class SEMaxLifeIncreaseInstance : SkillEffectInstance<SEMaxLifeIncrease>
{
    public SEMaxLifeIncreaseInstance(SEMaxLifeIncrease data) : base(data) { }
}