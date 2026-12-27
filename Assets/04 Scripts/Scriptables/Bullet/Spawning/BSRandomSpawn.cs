using UnityEngine;

[CreateAssetMenu(fileName = "BSRS_Name", menuName = "Scriptable Objects/Bullets/Spawning/Random Spawn")]
public class BSRandomSpawn : BulletSpawning
{
    [Header("Random")]
    [Tooltip("Pool de spawns parmi lesquels choisir à chaque throw.")]
    [SerializeField] private BulletSpawning[] bulletSpawns;

    [Tooltip("Si le spawn choisi est le même pour un bullet throw entier.")]
    [SerializeField] private bool uniqueSpawnPerThrow = true;
    
    protected override (Vector2 p, float r) GetSpawn(float time01, (bool x, bool y) mirror, float count01, Vector2 pos, float throwRandom01)
    {
        if (bulletSpawns == null || bulletSpawns.Length == 0) return (Vector2.zero, 0f);

        int index = uniqueSpawnPerThrow
            ? (throwRandom01 == 1f ? bulletSpawns.Length - 1 : Mathf.FloorToInt(throwRandom01 * bulletSpawns.Length))
            : Random.Range(0, bulletSpawns.Length);
        
        return bulletSpawns[index].GetCombinedSpawn(time01, mirror, count01, throwRandom01);
    }

    protected override void OnDrawOwnGizmos()
    {
        foreach (BulletSpawning spawn in bulletSpawns)
        {
            spawn.OnDrawGizmos();
        }
    }
}