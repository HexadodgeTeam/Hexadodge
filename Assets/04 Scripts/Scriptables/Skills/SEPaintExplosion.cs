using UnityEngine;

[CreateAssetMenu(fileName = "SE_PE_Name", menuName = "Scriptable Objects/Skills/Effects/Paint Explosion")]
public class SEPaintExplosion : SkillEffect
{
    [SerializeField] private float radius;

    public override void OnAttack()
    {
        SkillManager.Instance.PaintExplosion(radius);
    }
}