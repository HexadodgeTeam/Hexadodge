using UnityEngine;

[CreateAssetMenu(fileName = "SE_CB_Name", menuName = "Scriptable Objects/Skills/Effects/Clear Bullets")]
public class SEClearBullets : SkillEffect
{
    public override void OnAttack()
    {
        SkillManager.Instance.ClearBullets();
    }
}