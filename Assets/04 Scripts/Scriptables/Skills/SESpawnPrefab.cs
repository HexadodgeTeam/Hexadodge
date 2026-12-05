using UnityEngine;

[CreateAssetMenu(fileName = "SE_SP_Name", menuName = "Scriptable Objects/Skills/Effects/Spawn Prefab")]
public class SESpawnPrefab : SkillEffect
{
    public GameObject prefab;
    public bool spawnOnLevelReached = false;
    public bool spawnOnAttack = true;
    public bool destroyOnAttack = false;
    public bool spawnOnPlayer = false;
    public bool attachToPlayer = false;
    public float destroyAfter = -1;

    public override SkillEffectInstance Instance() => new SESpawnPrefabInstance(this);
}

public class SESpawnPrefabInstance : SkillEffectInstance<SESpawnPrefab>
{
    private GameObject _prefabInstance;

    public SESpawnPrefabInstance(SESpawnPrefab data) : base(data) { }

    public override void OnLevelReached()
    {
        if (_data.spawnOnLevelReached) SpawnPrefab();
    }

    public override void OnAttack()
    {
        if (_data.destroyOnAttack && _prefabInstance) Object.Destroy(_prefabInstance); 
        if (_data.spawnOnAttack) SpawnPrefab();
    }

    public override void Clear()
    {
        if (_prefabInstance) Object.Destroy(_prefabInstance);
    }

    private void SpawnPrefab()
    {
        _prefabInstance = Object.Instantiate(_data.prefab, 
            _data.spawnOnPlayer ? Player.Pos : Vector3.zero,
            Quaternion.identity);

        if (_data.attachToPlayer)
            _prefabInstance.transform.parent = SkillManager.Instance.GetPlayerTransform();

        if (_data.destroyAfter > 0)
        {
            Object.Destroy(_prefabInstance, _data.destroyAfter);
        }
    }
}