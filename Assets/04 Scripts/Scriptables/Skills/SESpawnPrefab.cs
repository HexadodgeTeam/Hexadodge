using UnityEngine;

[CreateAssetMenu(fileName = "SE_SP_Name", menuName = "Scriptable Objects/Skills/Effects/Spawn Prefab")]
public class SESpawnPrefab : SkillEffect
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private bool spawnOnLevelReached = false;
    [SerializeField] private bool spawnOnAttack = true;
    [SerializeField] private bool destroyOnAttack = false;
    [SerializeField] private bool spawnOnPlayer = false;
    [SerializeField] private bool attachToPlayer = false;
    [SerializeField] private float destroyAfter = -1;

    private GameObject _prefabInstance;
    
    public override void OnLevelReached()
    {
        if (spawnOnLevelReached) SpawnPrefab();
    }

    public override void OnAttack()
    {
        if (destroyOnAttack && _prefabInstance) Destroy(_prefabInstance); 
        if (spawnOnAttack) SpawnPrefab();
    }

    private void SpawnPrefab()
    {
        _prefabInstance = Instantiate(prefab, spawnOnPlayer ? Player.Pos : Vector3.zero, Quaternion.identity);

        if (attachToPlayer)
            _prefabInstance.transform.parent = SkillManager.Instance.GetPlayerTransform();

        if (destroyAfter > 0)
        {
            Destroy(_prefabInstance, destroyAfter);
        }
    }
}