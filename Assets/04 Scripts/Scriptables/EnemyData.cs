using UnityEngine;

[CreateAssetMenu(fileName = "E_Name", menuName = "Scriptable Objects/Enemy")]
public class EnemyData : ScriptableObject
{
    public int maxHealth;
    
    public RuntimeAnimatorController animator;
    
    [Tooltip("Durée de l'animation de transition vers le prochain combat.")]
    public float transitionDuration = 1f;

    [Tooltip("Material de l'ennemi. Utilisé pour le colorer en jeu.")]
    public Material material;
}