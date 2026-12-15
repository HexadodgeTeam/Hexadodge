using UnityEngine;

public class BulletBlocker : MonoBehaviour, IBulletCollidable
{
    [SerializeField] private bool destroyOnHit = false;
    
    public bool IsInvincible => false;
    
    public bool TakeDamage(int amount, Bullet bullet)
    {
        bullet.Die(BulletProperties.BulletDeathType.Blocked);
        if (destroyOnHit) Destroy(gameObject);
        
        return false;
    }

    public bool Heal(int amount)
    {
        return false;
    }
}