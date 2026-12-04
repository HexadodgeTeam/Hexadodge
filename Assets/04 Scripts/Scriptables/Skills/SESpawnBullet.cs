using UnityEngine;

[CreateAssetMenu(fileName = "SE_SB_Name", menuName = "Scriptable Objects/Skills/Effects/Spawn Bullet")]
public class SESpawnBullet : SkillEffect
{
    [SerializeField] private BulletThrow[] bulletThrows;
    [SerializeField] private bool spawnOnLevelReached = false;
    [SerializeField] private bool spawnOnAttack = true;
    
    private BulletThrowInstance[] _bulletThrows;

    public override void OnStart()
    {
        _bulletThrows = new BulletThrowInstance[bulletThrows.Length];

        for (int i = 0; i < bulletThrows.Length; i++)
        {
            _bulletThrows[i] = bulletThrows[i].Instance(SkillManager.Instance.SpawnBullet);
        }
    }

    public override void OnLevelReached()
    {
        if (spawnOnLevelReached) SpawnBullet();
    }

    public override void OnAttack()
    {
        if (spawnOnAttack) SpawnBullet();
    }

    private void SpawnBullet()
    {
        foreach (BulletThrowInstance bulletThrow in _bulletThrows)
        {
            bulletThrow.SpawnBullet(0f);
        }
    }
}