using UnityEngine;

[CreateAssetMenu(fileName = "BTF_Name", menuName = "Scriptable Objects/Bullets/Transform/FollowPlayer")]
public class BTFollowPlayer : BulletTransform
{
    [Header("Player Follow")]
    [Tooltip("Le bullet suit le mouvement du joueur sur l'axe X et Y par ces facteurs.")]
    [SerializeField] internal Vector2Curve playerFollowMultiplier;

    public override BulletTransformInstance Instance(Vector2 bulletPos) => new BTFollowPlayerInstance(this, bulletPos);
}

public class BTFollowPlayerInstance : BulletTransformInstance
{
    private Vector2CurveInstance _playerFollowMultiplier;

    public BTFollowPlayerInstance(BTFollowPlayer data, Vector2 bulletPos) : base(data, bulletPos)
    {
        _playerFollowMultiplier = data.playerFollowMultiplier.Instance();
    }
    
    protected override (Vector2 p, float r, Vector2 s) TransformTimed((bool x, bool y) mirror, Vector2 forward,
        float lifetime01, Vector2 pos)
    {
        Vector2 p = Vector2.zero;
        p += Player.Delta * _playerFollowMultiplier.Eval(lifetime01);
        
        return (p, 0f, Vector2.one);
    }

    public override void ReRollTransform(Vector2 bulletPos)
    {
        base.ReRoll();
        _playerFollowMultiplier.ReRoll();
    }
}