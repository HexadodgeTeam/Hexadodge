public interface IBulletCollidable
{
    public bool IsInvincible { get; }

    public bool TakeDamage(int amount, Bullet bullet);

    public bool Heal(int amount);
}