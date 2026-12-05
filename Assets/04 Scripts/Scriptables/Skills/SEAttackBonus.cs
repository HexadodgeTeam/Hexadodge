using UnityEngine;

[CreateAssetMenu(fileName = "SE_AB_Name", menuName = "Scriptable Objects/Skills/Effects/Attack Bonus")]
public class SEAttackBonus : SkillEffect
{
    [Tooltip("Bonus d'attaque du joueur. Addition.")]
    public int attackBonus = 1;

    public override SkillEffectInstance Instance() => new SEAttackBonusInstance(this);
}

public class SEAttackBonusInstance : SkillEffectInstance<SEAttackBonus>
{
    public SEAttackBonusInstance(SEAttackBonus data) : base(data) { }
    
    public override void OnLevelReached()
    {
        SkillManager.Instance.AddAttackBonus(_data.attackBonus);
    }

    public override void OnAttack()
    {
        SkillManager.Instance.AddAttackBonus(-_data.attackBonus);
    }

    public override void Clear()
    {
        SkillManager.Instance.ResetAttackBonus();
    }
}