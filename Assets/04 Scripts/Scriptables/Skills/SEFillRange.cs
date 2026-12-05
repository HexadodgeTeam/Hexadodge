using UnityEngine;

[CreateAssetMenu(fileName = "SE_FR_Name", menuName = "Scriptable Objects/Skills/Effects/Fill Range")]
public class SEFillRange : SkillEffect
{
    [Tooltip("Multiplicateur du rayon de peinture du joueur.")]
    public float fillRangeMultiplier = 1f;

    public override SkillEffectInstance Instance() => new SEFillRangeInstance(this);
}

public class SEFillRangeInstance : SkillEffectInstance<SEFillRange>
{
    public SEFillRangeInstance(SEFillRange data) : base(data) { }
    
    public override void OnLevelReached()
    {
        SkillManager.Instance.MultiplyFillRange(_data.fillRangeMultiplier);
    }

    public override void OnAttack()
    {
        SkillManager.Instance.MultiplyFillRange(1f / _data.fillRangeMultiplier);
    }

    public override void Clear()
    {
        SkillManager.Instance.ResetFillRangeMultiplier();
    }
}