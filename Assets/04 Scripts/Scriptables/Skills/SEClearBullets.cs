using UnityEngine;

[CreateAssetMenu(fileName = "SE_CB_Name", menuName = "Scriptable Objects/Skills/Effects/Clear Bullets")]
public class SEClearBullets : SkillEffect
{
    public override SkillEffectInstance Instance() => new SEClearBulletsInstance(this);
}

public class SEClearBulletsInstance : SkillEffectInstance<SEClearBullets>
{
    public SEClearBulletsInstance(SEClearBullets data) : base(data) { }
    
    public override void OnAttack()
    {
        SkillManager.Instance.ClearBullets();
    }
}