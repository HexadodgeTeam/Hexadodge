using UnityEngine;

public interface IBulletTransformable
{
    (bool x, bool y) Mirror { get; }
    Vector2 Forward { get; }
    Vector2 Pos { get; }

    public void SetLayer(bool behindTerrain);
    public void SetOrderInLayer(int orderInLayer);
}