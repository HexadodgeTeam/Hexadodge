using System;
using UnityEngine;

[Serializable]
public class BulletAnimation
{
    public FloatCurve period;
    public Sprite sprite;
    public bool enableSpriteOverLifetime;
    public Sprite[] spriteOverLifetime;
    public IntCurve spriteOverLifetimeCurve;
    public ParticleSystem.MinMaxGradient color = Color.white;
    public bool enableOrderInLayer = true;
    public IntCurve orderInLayer;
    public bool inheritMirrorSprite = true;

    public BulletAnimationInstance Instance() => new(this);
}

public class BulletAnimationInstance
{
    private readonly BulletAnimation _data;
    private GradientInstance _gradientInstance;
    private IntCurveInstance _spriteOverLifetimeInstance;
    private IntCurveInstance _orderInLayerInstance;
    private PeriodTimer _periodTimer;

    public BulletAnimationInstance(BulletAnimation data)
    {
        _data = data;
        _gradientInstance = new GradientInstance(data.color);
        if (data.enableSpriteOverLifetime) _spriteOverLifetimeInstance = data.spriteOverLifetimeCurve.Instance();
        _orderInLayerInstance = data.orderInLayer.Instance();
        _periodTimer = new PeriodTimer(data.period);
    }

    public Sprite GetSpriteOverLifetime(float lifetime01)
    {
        float period01 = _periodTimer.GetPeriod01(lifetime01);
        int index = _spriteOverLifetimeInstance.Eval(period01);

        if (index >= 0 && index < _data.spriteOverLifetime.Length)
            return _data.spriteOverLifetime[_spriteOverLifetimeInstance.Eval(period01)];
        
        return null;
    }

    public int GetOrderInLayerOverLifetime(float lifetime01)
    {
        float period01 = _periodTimer.GetPeriod01(lifetime01);
        return _orderInLayerInstance.Eval(period01);
    }
    
    public Color GetColor(float lifetime01)
    {
        float period01 = _periodTimer.GetPeriod01(lifetime01);
        return _gradientInstance.Eval(period01);
    }

    public void ReRoll()
    {
        _gradientInstance.ReRoll();
        if (_data.enableSpriteOverLifetime) _spriteOverLifetimeInstance.ReRoll();
        _orderInLayerInstance.ReRoll();
        _periodTimer.ReRoll();
    }
}
