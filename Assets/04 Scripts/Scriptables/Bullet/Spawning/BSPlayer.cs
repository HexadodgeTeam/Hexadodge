using UnityEngine;

[CreateAssetMenu(fileName = "BSP_Name", menuName = "Scriptable Objects/Bullets/Spawning/Player")]
public class BSPlayer : BulletSpawning
{
    public bool copyX = true;
    public bool copyY = true;
    
    protected override (Vector2 p, float r) GetSpawn(float time01, (bool x, bool y) mirror, float count01, Vector2 pos, float throwRandom01)
    {
        return (new Vector2(copyX ? Player.Pos.x : 0f, copyY ? Player.Pos.y : 0f), 0f);
    }

    protected override void OnDrawOwnGizmos()
    {
    }
}