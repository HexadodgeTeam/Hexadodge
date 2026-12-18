using UnityEngine;

[CreateAssetMenu(fileName = "SE_SB_Name", menuName = "Scriptable Objects/Skills/Effects/Spawn Bullet")]
public class SESpawnBullet : SkillEffect
{
    public BulletThrow[] bulletThrows;
    public bool spawnOnLevelReached = false;
    public bool spawnOnAttack = true;
    public bool spawnOnPhaseEnd = false;
    public bool spawnOnFightEnd = false;

    public override SkillEffectInstance Instance() => new SESpawnBulletInstance(this);
}

public class SESpawnBulletInstance : SkillEffectInstance<SESpawnBullet>
{
    private readonly BulletThrowInstance[] _bulletThrows;
    
    public SESpawnBulletInstance(SESpawnBullet data) : base(data)
    {
        _bulletThrows = new BulletThrowInstance[data.bulletThrows.Length];
        
        for (int i = 0; i < data.bulletThrows.Length; i++)
        {
            _bulletThrows[i] = data.bulletThrows[i].Instance(SkillManager.Instance.SpawnBullet);
        }
    }

    public override void OnLevelReached()
    {
        if (_data.spawnOnLevelReached) SpawnBullet();
    }

    public override void OnAttack()
    {
        if (_data.spawnOnAttack) SpawnBullet();
    }

    public override void OnPhaseEnd()
    {
        if (_data.spawnOnPhaseEnd) SpawnBullet();
    }

    public override void OnFightEnd()
    {
        if (_data.spawnOnFightEnd) SpawnBullet();
    }

    private void SpawnBullet()
    {
        foreach (BulletThrowInstance bulletThrow in _bulletThrows)
        {
            bulletThrow.SpawnBullet(0f);
        }
    }
}