using System;
using UnityEngine;

[CreateAssetMenu(fileName = "BTH_Name", menuName = "Scriptable Objects/Bullets/Transform/Height")]
public class BTHeight : BulletTransform
{
    [Header("Height")]
    [Tooltip("Hauteur du bullet. Sa hauteur affecte sa taille. S'il est en dessous de 0, il est affiché sous le" +
             " terrain, et sa hitbox est désactivée.")]
    public FloatCurve height;
    
    public override BulletTransformInstance Instance(IBulletTransformable bt) => new BTHeightInstance(this, bt);
}

public class BTHeightInstance : BulletTransformInstance
{
    private FloatCurveInstance _height;
    private bool _isBehindTerrain = false;

    public BTHeightInstance(BTHeight data, IBulletTransformable bt) : base(data, bt)
    {
        _height = data.height.Instance();
        
        float height = _height.Eval(0f);
        RefreshLayer(height, bt);
    }
    
    protected override (Vector2 p, float r, Vector2 s) TransformTimed(IBulletTransformable bt, float lifetime01)
    {
        float height = _height.Eval(lifetime01);

        RefreshLayer(height, bt);
        bt.SetOrderInLayer((int)(height * 100f));

        return (Vector2.zero, 0f, Vector2.one * Mathf.Pow(2, height));
    }

    public override void ReRollTransform(IBulletTransformable bt)
    {
        base.ReRoll();
        _height.ReRoll();
        float height = _height.Eval(0f);
        RefreshLayer(height, bt);
    }

    private void RefreshLayer(float height, IBulletTransformable bt)
    {
        if (height < 0 && !_isBehindTerrain)
        {
            _isBehindTerrain = true;
            bt.SetLayer(true);
        }
        else if (height >= 0 && _isBehindTerrain)
        {
            _isBehindTerrain = false;
            bt.SetLayer(false);
        }
    }
}