using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Game", menuName = "Scriptable Objects/Game")]
public class GameData : ScriptableObject
{
    public FightParameters fight;

    public VibrationSettings vibrations;

    [Tooltip("Tous les combats du jeu. Un combat doit être enregistré ici pour être sauvegardé correctement.")]
    public FightData[] gameFights;
    
    [Tooltip("Tous les skills du jeu. Un skill doit être enregistré ici pour fonctionner correctement.")]
    public SkillData[] gameSkills;

    [Tooltip("Ces skills sont donnés au début d'une nouvelle sauvegarde.")]
    public SkillData[] startSkills;

    public SkillData GetSkillByID(int id)
    {
        return gameSkills[id];
    }

    public int GetSkillID(SkillData skill)
    {
        for (var id = 0; id < gameSkills.Length; id++)
        {
            if (skill == gameSkills[id]) return id;
        }

        throw new IndexOutOfRangeException("Skill is not found in game skills. Please update game data.");
    }

    public FightData GetFightByID(int id)
    {
        foreach (FightData f in gameFights)
        {
            if (f.id == id)
            {
                return f;
            }
        }

        return null;
    }
}

[Serializable]
public class FightParameters
{
    [Header("Controls")]
    public float baseSensitivity = 2f;
    [Header("Attack")]
    public int[] attackPowers;
    [Min(0f)] public float attackSlowdownTimeScale = 0.1f;
    public AnimationCurve attackSlowdownIn = new(new Keyframe(0, 0), new Keyframe(1, 1));
    public float attackSlowdownInDuration = 0.3f;
    public AnimationCurve attackSlowdownOut = new(new Keyframe(0, 0), new Keyframe(1, 1));
    public float attackSlowdownOutDuration = 0.2f;
}

[Serializable]
public class VibrationSettings
{
    [Serializable]
    public class Vibration
    {
        [Tooltip("Durée de la vibration en millisecondes.")]
        public long milliseconds = 100;
        [Tooltip("Force de la vibration (ne fonctionne pas sur tous les téléphones).")]
        public float strength = 0.5f;
        
        public void Vibrate()
        {
            AndroidVibration.Vibrate(milliseconds, strength);
        }
    }

    [Tooltip("Afficher les vibrations dans les logs.")]
    public bool logVibrations = false;
    [Tooltip("Vibration à l'attaque du joueur (le moment où il double tap).")]
    public Vibration playerAttack;
    [Tooltip("Vibration lorsque le joueur prend des dégâts.")]
    public Vibration playerHit;
    [Tooltip("Vibration lorsque l'ennemi prend des dégâts (après l'animation d'attaque).")]
    public Vibration enemyHit;
    [Tooltip("Vibrations lorsque les paliers respectifs sont atteints.")]
    public Vibration[] fillLevelsReached;
}