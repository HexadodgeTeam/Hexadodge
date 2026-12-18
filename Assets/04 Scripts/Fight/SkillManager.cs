using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillManager : MonoBehaviour
{
    public static SkillManager Instance { get; private set; }
    
    [SerializeField] private Player player;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private BulletSpawner bulletSpawner;
    [SerializeField] private AbstractFight fight;
    [SerializeField] private float paintExplosionDelay = 0.73f;
    [SerializeField] private FillManager fillManager;

    private List<SEAmplifiedImpactType> _amplifiedImpactTypeSEs = new();

    private void Awake()
    {
        Instance = this;
    }

    public void ResetFillRangeMultiplier()
    {
        player.FillRangeMultiplier = 1f;
    }
    
    public void MultiplyFillRange(float multiplier)
    {
        player.SmoothRangeMultiplier(player.FillRangeMultiplier * multiplier, 0.5f, true);
    }
    
    public void AddAttackBonus(int value)
    {
        fight.AddAttackBonus(value);
    }

    public void ResetAttackBonus()
    {
        fight.ResetAttackBonus();
    }

    public void SpawnBullet(BulletSpawn spawn)
    {
        bulletSpawner.SpawnBullet(spawn);
    }
    
    public void ClearBullets()
    {
        bulletSpawner.ClearBullets();
    }

    public void PaintExplosion(float radius)
    {
        StartCoroutine(PaintExplosionRoutine(radius));
    }

    private IEnumerator PaintExplosionRoutine(float radius)
    {
        yield return new WaitForSeconds(paintExplosionDelay);
        
        player.PaintCircle(radius);
    }

    public Transform GetPlayerTransform()
    {
        return player.transform;
    }

    public void RegenPlayer(int amount)
    {
        playerHealth.Heal(amount);
    }

    public void IncreaseMaxHealth(int amount)
    {
        playerHealth.MaxHealthBonus += amount;
    }

    public void ResetMaxHealth()
    {
        playerHealth.MaxHealthBonus = 0;
    }

    public void EnableShield(float time)
    {
        playerHealth.EnableShield(time);
    }

    public void AddLevelOffset(int level, float offset)
    {
        fillManager.SkillFractionsOffset[level] += offset;
    }

    public void ResetLevelOffsets()
    {
        fillManager.ResetOffset();
    }

    public void AddAmplifiedImpactTypeSE(SEAmplifiedImpactType se)
    {
        _amplifiedImpactTypeSEs.Add(se);
    }

    public void ClearAmplifiedImpactTypeSEs()
    {
        _amplifiedImpactTypeSEs.Clear();
    }

    public int GetAmplifiedImpact(BulletProperties.ImpactType impactType, int impactPower)
    {
        foreach (SEAmplifiedImpactType se in _amplifiedImpactTypeSEs)
        {
            if (se.impactType != impactType) continue;

            switch (se.amplifyType)
            {
                case SEAmplifiedImpactType.AmplifyType.Add:
                    impactPower += se.amplifyValue;
                    break;
                case SEAmplifiedImpactType.AmplifyType.Multiply:
                    impactPower *= se.amplifyValue;
                    break;
            }
        }

        return impactPower;
    }
}