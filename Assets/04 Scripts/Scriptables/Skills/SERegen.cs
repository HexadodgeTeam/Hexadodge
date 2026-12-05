using UnityEngine;

[CreateAssetMenu(fileName = "SE_R_Name", menuName = "Scriptable Objects/Skills/Effects/Regen")]
public class SERegen : SkillEffect
{
    public int regenGain = 1;
    public bool regenOnAttack = false;
    public bool regenOnPhaseEnd = false;
    public bool regenOnFightEnd = true;
    
    public override SkillEffectInstance Instance() => new SERegenInstance(this);
}

public class SERegenInstance : SkillEffectInstance<SERegen>
{
    public SERegenInstance(SERegen data) : base(data) { }

    public override void OnAttack()
    {
        if (_data.regenOnAttack)
            SkillManager.Instance.RegenPlayer(_data.regenGain);
    }

    public override void OnPhaseEnd()
    {
        if (_data.regenOnPhaseEnd)
            SkillManager.Instance.RegenPlayer(_data.regenGain);
    }

    public override void OnFightEnd()
    {
        if (_data.regenOnFightEnd)
            SkillManager.Instance.RegenPlayer(_data.regenGain);
    }
}