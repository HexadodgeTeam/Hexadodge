using UnityEngine;
[CreateAssetMenu(fileName = "S_Name", menuName = "Scriptable Objects/Skills/Skill")]
public class SkillData : ScriptableObject
{
  [Tooltip("Id de la compétence. Doit être unique, et correspondre à son emplacement dans la GameData.")]
  public int ID;
  public string Name;
  [TextArea] public string Description;
  public Sprite Icon;
  public string lore;
  public Rarity rarity;
  public Condition condition;
  
  [Tooltip("Palier de la compétence (commence à 1 pour le premier palier).\n" +
           "Si 0, est actif en continu.")]
  public int level;

  [Tooltip("Effets actifs de la compétence (se déclenchent à l'attaque).")]
  public ActiveSkillEffect[] activeEffects;
    
  [Tooltip("Effets passifs de la compétence (se déclenchent quand le palier est débloqué).")]
  public PassiveSkillEffect[] passiveEffects;

  public void OnLevelReached(int levelFrom0)
  {
    if (levelFrom0 + 1 == level)
    {
      foreach (PassiveSkillEffect passive in passiveEffects)
      {
        passive.OnLevelReached();
      }
    }
  }

  public void OnAttack(int levelFrom0)
  {
    if (levelFrom0 + 1 >= level)
    {
      foreach (ActiveSkillEffect active in activeEffects)
      {
        active.OnAttack();
      }

      foreach (PassiveSkillEffect passive in passiveEffects)
      {
        passive.OnAttack();
      }
    }
  }
}
public enum Condition
{
  Pallier_01 = 1,
  Pallier_02 = 2,
  Pallier_03 = 3,
  Die = 4,
  TakeDammage = 5
}
public enum Rarity
{
  Neutre = 0,
  Commun = 1,
  Rare = 2,
  Epique = 3
}
