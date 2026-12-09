using System;
using UnityEngine;

[CreateAssetMenu(fileName = "BTA_Name", menuName = "Scriptable Objects/Bullets/Transform/Attract")]
public class BTAttract : BulletTransform
{
    internal enum TargetType
    {
        WorldPos,
        Player
    }

    [Header("Attract")]
    [Tooltip("Référentiel de l'aimant.\n" +
             "WorldPos : coordonnées (0, 0) du monde (modifiable avec l'offset).\n" +
             "Player : coordonnées du joueur.")]
    [SerializeField]
    internal TargetType targetType = TargetType.Player;

    [Tooltip("Offset par rapport au référentiel.")]
    [SerializeField]
    internal Vector2Curve targetOffset;

    [Tooltip("Vitesse vers l'aimant.")]
    [SerializeField]
    internal FloatCurve attractSpeed;
    
    public override BulletTransformInstance Instance(Vector2 bulletPos) => new BTAttractInstance(this, bulletPos);
}

public class BTAttractInstance : BulletTransformInstance
{
    private readonly BTAttract _data;
    private Vector2CurveInstance _targetOffset;
    private FloatCurveInstance _attractSpeed;

    public BTAttractInstance(BTAttract data, Vector2 bulletPos) : base(data, bulletPos)
    {
        _data = data;
        _targetOffset = data.targetOffset.Instance();
        _attractSpeed = data.attractSpeed.Instance();
    }
    
    protected override (Vector2 p, float r, Vector2 s) TransformTimed((bool x, bool y) mirror, Vector2 forward,
        float lifetime01, Vector2 pos)
    {
        Vector2 target = _targetOffset.Eval(lifetime01) + _data.targetType switch
        {
            BTAttract.TargetType.WorldPos => new Vector2(0, 0),
            BTAttract.TargetType.Player => Player.Pos,
            _ => throw new ArgumentOutOfRangeException()
        };

        Vector2 bulletToTarget = target - pos;

        Vector2 direction = bulletToTarget.normalized;
        float speed = _attractSpeed.Eval(lifetime01) * Game.DeltaTime;

        return (direction * speed, 0f, Vector2.one);
    }

    public override void ReRollTransform(Vector2 bulletPos)
    {
        base.ReRoll();
        _targetOffset.ReRoll();
        _attractSpeed.ReRoll();
    }
}