using UnityEngine;

public abstract class SkillEffect : ScriptableObject
{
    public virtual void OnStart() {}
    
    public virtual void OnLevelReached() {}

    public virtual void OnAttack() {}
}