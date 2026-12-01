using System;
using UnityEngine;
using Properties = BulletProperties.ExplosionInstance;

[CreateAssetMenu(fileName = "BEI_Name", menuName = "Scriptable Objects/Bullets/Emitter/Interval")]
public class BEInterval : BulletEmitter
{
    [Tooltip("Intervalle d'émission.")]
    public FloatCurve interval;

    public override BulletEmitterInstance Instance(Action<Properties> spawnAction) => new BEIntervalInstance(this, spawnAction);
}

public class BEIntervalInstance : BulletEmitterInstance
{
    private FloatCurveInstance _interval;
    private float _throwTimer = 0f;

    public BEIntervalInstance(BEInterval data, Action<Properties> spawnAction) : base(data, spawnAction)
    {
        _interval = data.interval.Instance();
    }

    public override void Tick(float time01)
    {
        if (_throwTimer > 0f)
        {
            _throwTimer -= Game.DeltaTime;
        }
        else
        {
            float period01 = GetPeriod01(time01);
            
            SpawnProjectiles();
            
            _throwTimer = _interval.Eval(period01);
        }
    }

    public override void ReRoll()
    {
        base.ReRoll();
        
        _interval.ReRoll();
        _throwTimer = 0f;
    }
}