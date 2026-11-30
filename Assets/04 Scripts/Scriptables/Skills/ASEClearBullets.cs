using UnityEngine;

[CreateAssetMenu(fileName = "ASE_CB_Name", menuName = "Scriptable Objects/Skills/Active Effects/Clear Bullets")]
public class ASEClearBullets : ActiveSkillEffect
{
    public override void OnAttack()
    {
        SkillManager.Instance.ClearBullets();
    }
}