using UnityEngine;

[CreateAssetMenu(fileName = "SE_SP_Name", menuName = "Scriptable Objects/Skills/Effects/Spawn Prefab")]
public class SESpawnPrefab : SkillEffect
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private bool spawnOnLevelReached = false;
    [SerializeField] private bool spawnOnAttack = true;
    [SerializeField] private bool spawnOnPlayer = false;
    [SerializeField] private bool attachToPlayer = false;
    [SerializeField] private float destroyAfter = -1;

    public override void OnLevelReached()
    {
        if (spawnOnLevelReached) SpawnPrefab();
    }

    public override void OnAttack()
    {
        if (spawnOnAttack) SpawnPrefab();
    }

    private void SpawnPrefab()
    {
        GameObject go = Instantiate(prefab, spawnOnPlayer ? Player.Pos : Vector3.zero, Quaternion.identity);

        if (attachToPlayer)
            go.transform.parent = SkillManager.Instance.GetPlayerTransform();

        if (destroyAfter > 0)
        {
            Destroy(go, destroyAfter);
        }
    }
}