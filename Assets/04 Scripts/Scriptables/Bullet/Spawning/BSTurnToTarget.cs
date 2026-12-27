using System;
using UnityEngine;
using Random = UnityEngine.Random;

[CreateAssetMenu(fileName = "BST_Name", menuName = "Scriptable Objects/Bullets/Spawning/Turn To Target")]
public class BSTurnToTarget : BulletSpawning
{
    private enum TargetType
    {
        WorldPos,
        Player
    }

    [Header("Turn To Target")]
    [Tooltip("Référentiel de la cible vers laquelle se tourner.\n" +
             "WorldPos : coordonnées (0, 0) du monde (modifiable avec l'offset).\n" +
             "Player : coordonnées du joueur.")]
    [SerializeField]
    private TargetType targetType = TargetType.Player;

    [Tooltip("Offset par rapport au référentiel à cibler.")]
    [SerializeField]
    private Vector2Curve targetOffset;

    [Tooltip("Offset de rotation. Exemple : un offset de 180 fera spawn la bullet dos à la cible.")]
    [SerializeField]
    private FloatCurve rotationOffset;
    
    protected override (Vector2 p, float r) GetSpawn(float time01, (bool x, bool y) mirror, float count01, Vector2 pos, float throwRandom01)
    {
        Vector2 target = targetOffset.Eval(time01, Random.value, Random.value) + targetType switch
        {
            TargetType.WorldPos => new Vector2(0, 0),
            TargetType.Player => Player.Pos,
            _ => throw new ArgumentOutOfRangeException()
        };

        Vector2 bulletToTarget = target - pos;
        
        float signedAngle = Vector2.SignedAngle(Vector2.right, bulletToTarget);
        float rotation = signedAngle + rotationOffset.Eval(time01, Random.value);
        
        return (Vector2.zero, rotation);
    }

    protected override void OnDrawOwnGizmos()
    {
    }
}