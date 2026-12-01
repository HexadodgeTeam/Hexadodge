using System;
using UnityEngine;
using Properties = BulletProperties.ExplosionInstance;

[CreateAssetMenu(fileName = "BEC_Name", menuName = "Scriptable Objects/Bullets/Emitter/Curve")]
public class BECurve : BulletEmitter
{
    [Tooltip("Curve d'émission. À chaque fois que la curve passe de <= 0 à > 0, un bullet est émis.")]
    public FloatCurve curve = new(new ParticleSystem.MinMaxCurve());

    public override BulletEmitterInstance Instance(Action<Properties> spawnAction) => new BECurveInstance(this, spawnAction);
}

public class BECurveInstance : BulletEmitterInstance
{
    private FloatCurveInstance _curve;
    private bool _hasEmitted = false;

    public BECurveInstance(BECurve data, Action<Properties> spawnAction) : base(data, spawnAction)
    {
        _curve = data.curve.Instance();
    }

    public override void Tick(float time01, float lifetime)
    {
        float period01 = GetPeriod01(time01);

        if (_curve.Eval(period01) > 0)
        {
            if (!_hasEmitted)
            {
                SpawnProjectiles();
                _hasEmitted = true;
            }
        }
        else
        {
            _hasEmitted = false;
        }
    }

    public override void ReRoll()
    {
        base.ReRoll();
        
        _curve.ReRoll();
        _hasEmitted = false;
    }
}