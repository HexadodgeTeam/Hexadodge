using System;
using UnityEngine;
using Properties = BulletProperties.ExplosionInstance;

public abstract class BulletEmitter : PeriodData
{
    [Header("Emitter")]
    [Tooltip("Propriétés de l'émission. Format identique aux explosions")]
    public BulletProperties.Explosion properties;
    
    public abstract BulletEmitterInstance Instance(Action<Properties> spawnAction);
}

public abstract class BulletEmitterInstance : PeriodDataInstance
{
    private readonly Properties _properties;
    private readonly Action<Properties> _spawnAction;

    protected BulletEmitterInstance(BulletEmitter data, Action<Properties> spawnAction) : base(data)
    {
        _properties = data.properties.Instance();
        _spawnAction = spawnAction;
    }
    
    protected void SpawnProjectiles()
    {
        _spawnAction.Invoke(_properties);
    }

    public abstract void Tick(float time01, float lifetime);
    
    public override void ReRoll()
    {
        base.ReRoll();
        
        _properties.ReRoll();
    }
}