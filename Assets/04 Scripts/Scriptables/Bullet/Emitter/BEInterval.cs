using System;
using UnityEngine;
using Properties = BulletProperties.ExplosionInstance;

[CreateAssetMenu(fileName = "BEI_Name", menuName = "Scriptable Objects/Bullets/Emitter/Interval")]
public class BEInterval : BulletEmitter
{
    [Tooltip("Intervalle d'émission.")]
    public FloatCurve interval;

    [Tooltip("Temps (réel) où l'émission commence.")]
    public float startFromLifeTimeStart;

    [Tooltip("Temps (réel) avant la fin où l'émission finit.")]
    public float endFromLifetimeEnd;

    public override BulletEmitterInstance Instance(Action<Properties> spawnAction) => new BEIntervalInstance(this, spawnAction);
}

public class BEIntervalInstance : BulletEmitterInstance
{
    private BEInterval _data;
    private FloatCurveInstance _interval;
    private float _throwTimer = 0f;
    private float _start;

    public BEIntervalInstance(BEInterval data, Action<Properties> spawnAction) : base(data, spawnAction)
    {
        _data = data;
        _interval = data.interval.Instance();
        _start = Game.ScaledTime;
    }

    public override void Tick(float time01, float lifetime)
    {
        float realTime = Game.ScaledTime - _start;

        if (realTime < _data.startFromLifeTimeStart) return;
        if (realTime > lifetime - _data.endFromLifetimeEnd) return;
        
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
        _start = Game.ScaledTime;
    }
}