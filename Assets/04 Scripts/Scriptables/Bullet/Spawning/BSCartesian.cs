using System;
using UnityEngine;
using Random = UnityEngine.Random;

[CreateAssetMenu(fileName = "BSC_Name", menuName = "Scriptable Objects/Bullets/Spawning/Cartesian")]
public class BSCartesian : BulletSpawning
{
    [Tooltip("Ensemble de positions où le bullet peut apparaître au hasard.")]
    [SerializeField]
    private Vector2Curve[] positions;

    [Tooltip("Évaluer le X des positions depuis le nombre de bullets instanciés au lieu de la période.")]
    [SerializeField]
    private bool positionsXFromCount = false;
    
    [Tooltip("Évaluer le Y des positions depuis le nombre de bullets instanciés au lieu de la période.")]
    [SerializeField]
    private bool positionsYFromCount = false;
    
    [Tooltip("Ensemble de rotations dans lesquelles le bullet peut se diriger au hasard à l'apparition.\n" +
             "Laisser vide pour une rotation totalement aléatoire dans les 360 degrés.")]
    [SerializeField]
    private FloatCurve[] rotations;
    
    [Tooltip("Évaluer les rotations depuis le nombre de bullets instanciés au lieu de la période.")]
    [SerializeField]
    private bool rotationsFromCount = false;
    
    [Tooltip("Appairer les positions et les rotations des 2 tableaux ci-dessus, par index.\n" +
             "Exemple : la première position définie est associée à la première rotation définie.\n" +
             "Si activé, les deux tableaux doivent avoir le même nombre d'éléments.")]
    [SerializeField]
    private bool pairPositionWithRotation;

    protected override (Vector2 p, float r) GetSpawn(float time01, (bool x, bool y) mirror, float count01, Vector2 pos, float throwRandom01)
    {
        if (pairPositionWithRotation && positions.Length != rotations.Length)
            throw new Exception("Le nombre de positions diffère du nombre de rotations.");
        
        int randomPosIndex = Random.Range(0, positions.Length);
        int randomRotIndex = pairPositionWithRotation ? randomPosIndex : Random.Range(0, rotations.Length);

        Vector2 position = new Vector2(
            positions[randomPosIndex].x.Eval(positionsXFromCount ? count01 : time01, Random.value),
            positions[randomPosIndex].y.Eval(positionsYFromCount ? count01 : time01, Random.value));
        float rotation = rotations.Length > 0
            ? rotations[randomRotIndex].Eval(rotationsFromCount ? count01 : time01, Random.value)
            : Random.Range(0f, 360f);

        if (mirror.x) rotation = 180 - rotation;
        if (mirror.y) rotation = 360 - rotation;

        return (position, rotation);
    }

    protected override void OnDrawOwnGizmos()
    {
        for (var i = 0; i < positions.Length; i++)
        {
            Gizmos.color = Color.red;
            Rect? rect = positions[i].GetGizmosRect();
            
            if (rect.HasValue)
            {
                Vector3 center = rect.Value.center;
                Gizmos.DrawWireCube(center, rect.Value.size);

                if (rect.Value.size == Vector2.zero)
                {
                    Gizmos.DrawSphere(center, 0.05f);
                }
                
                if ((rotations.Length == 1 || pairPositionWithRotation) && i < rotations.Length && rotations[i].CanGizmo)
                {
                    Gizmos.color = Color.blue;
                    (float, float) angleRange = rotations[i].GetAngleRange();
                    Quaternion rotation = Quaternion.Euler(0, 0, angleRange.Item1);
                    Quaternion rotation2 = Quaternion.Euler(0, 0, angleRange.Item2);
                    Vector3 direction = rotation * Vector3.right;
                    Vector3 direction2 = rotation2 * Vector3.right;
                    Gizmos.DrawLine(center, center + direction * 0.5f);
                    Gizmos.DrawLine(center, center + direction2 * 0.5f);
                }
            }
        }
    }
}