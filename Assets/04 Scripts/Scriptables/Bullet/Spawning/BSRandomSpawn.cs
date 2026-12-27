using UnityEngine;

[CreateAssetMenu(fileName = "BSRS_Name", menuName = "Scriptable Objects/Bullets/Spawning/Random Spawn")]
public class BSRandomSpawn : BulletSpawning
{
    [Header("Random")]
    [Tooltip("Pool de spawns parmi lesquels choisir à chaque throw.")]
    [SerializeField] private BulletSpawning[] bulletSpawns;
    
    protected override (Vector2 p, float r) GetSpawn(float time01, (bool x, bool y) mirror, float count01, Vector2 pos)
    {
        if (bulletSpawns == null || bulletSpawns.Length == 0) return (Vector2.zero, 0f);

        return bulletSpawns[Random.Range(0, bulletSpawns.Length)].GetCombinedSpawn(time01, mirror, count01);
    }

    protected override void OnDrawOwnGizmos()
    {
        foreach (BulletSpawning spawn in bulletSpawns)
        {
            spawn.OnDrawGizmos();
        }
    }
}