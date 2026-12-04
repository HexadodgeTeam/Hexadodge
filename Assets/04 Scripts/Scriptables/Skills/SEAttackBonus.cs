using UnityEngine;

[CreateAssetMenu(fileName = "SE_AB_Name", menuName = "Scriptable Objects/Skills/Effects/Attack Bonus")]
public class SEAttackBonus : SkillEffect
{
    [Tooltip("Bonus d'attaque du joueur. Addition.")]
    [SerializeField] private int attackBonus = 1;
    
    public override void OnLevelReached()
    {
        SkillManager.Instance.AddAttackBonus(attackBonus);
    }

    public override void OnAttack()
    {
        SkillManager.Instance.AddAttackBonus(-attackBonus);
    }
}