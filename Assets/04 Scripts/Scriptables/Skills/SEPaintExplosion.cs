using UnityEngine;

[CreateAssetMenu(fileName = "SE_PE_Name", menuName = "Scriptable Objects/Skills/Effects/Paint Explosion")]
public class SEPaintExplosion : SkillEffect
{
    public float radius;
    public override SkillEffectInstance Instance() => new SEPaintExplosionInstance(this);
}

public class SEPaintExplosionInstance : SkillEffectInstance<SEPaintExplosion>
{
    public SEPaintExplosionInstance(SEPaintExplosion data) : base(data) { }
    
    public override void OnAttack()
    {
        SkillManager.Instance.PaintExplosion(_data.radius);
    }
}