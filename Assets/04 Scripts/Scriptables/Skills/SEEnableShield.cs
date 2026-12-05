using UnityEngine;

[CreateAssetMenu(fileName = "SE_ES_Name", menuName = "Scriptable Objects/Skills/Effects/Enable Shield")]
public class SEEnableShield : SkillEffect
{
    public float shieldDuration = 2f;
    
    public override SkillEffectInstance Instance() => new SEEnableShieldInstance(this);
}

public class SEEnableShieldInstance : SkillEffectInstance<SEEnableShield>
{
    public SEEnableShieldInstance(SEEnableShield data) : base(data) { }
    
    public override void OnAttack()
    {
        SkillManager.Instance.EnableShield(_data.shieldDuration);
    }
}