using UnityEngine;

public abstract class SkillEffect  : ScriptableObject
{
    public abstract SkillEffectInstance Instance();
}

public abstract class SkillEffectInstance
{
    protected readonly SkillEffect _data;
    
    protected SkillEffectInstance(SkillEffect data) => _data = data;
    
    public virtual void OnStart() {}
    
    public virtual void OnLevelReached() {}

    public virtual void OnAttack() {}
    
    public virtual void OnPhaseEnd() {}
    
    public virtual void Clear() {}
    
    public virtual void OnFightEnd() {}
}

public abstract class SkillEffectInstance<SE> : SkillEffectInstance where SE : SkillEffect
{
    protected new SE _data => (SE)base._data;

    protected SkillEffectInstance(SE data) : base(data) { }
}