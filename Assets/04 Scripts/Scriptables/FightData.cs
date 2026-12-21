using System;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "F_Name", menuName = "Scriptable Objects/Fight/Data")]
public class FightData : ScriptableObject, IGizmosDrawer
{
    [Tooltip("Id du combat. Doit être unique, et correspondre à sa place dans la GameData.")]
    [SerializeField] internal int id;
    
    [Tooltip("Titre du combat.")]
    [SerializeField] internal string title;
    
    [Tooltip("Difficulte du combat.")]
    [SerializeField] internal int Difficulty;
    
    [Tooltip("Durée d'attente entre 2 phases.\n" + "Utiliser une courbe ici n'a aucun effet.")]
    [SerializeField] internal FloatCurve waitBetweenPhases = 0.5f;
    
    [Tooltip("Les différent paliers du combat, contenant chacun une phase.")]
    [SerializeField] internal FightLevel[] levels;

    [Tooltip("Les données de l'ennemi.")]
    [SerializeField] internal EnemyData enemy;
    
    [Tooltip("Si défini, le combat enchaîne directement vers celui-ci sans repasser par le menu.")]
    [SerializeField] internal FightData nextFight;

    [Tooltip("Est-ce que le combat est le premier dans sa série (utilisé pour l'UI).")]
    public bool isFirstFight;

    [Tooltip("Arène du combat. Prefab définissant les collisions.")]
    [SerializeField]
    internal GameObject arenaPrefab;

    [Tooltip("Grille de remplissage du combat. Prefab définissant la zone à remplir.")]
    [SerializeField]
    internal Tilemap gridPrefab;
    
    [Tooltip("Point d'apparition du joueur au début du combat. Particulièrement utile si l'arène n'est pas accessible en 0 0.")]
    [SerializeField]
    internal Vector2 playerSpawnPoint;

    [Tooltip("Fond du combat.")]
    [SerializeField]
    internal GameObject backgroundPrefab;
    
    [Tooltip("Bordure de l'arène. Prefab.")]
    [SerializeField]
    internal ArenaBorder borderPrefab;

    [Tooltip("Position Y de l'UI de vie joueur. Si -1, reste par défaut.")]
    [SerializeField]
    internal float healthUiY = -1;

    [Tooltip("Faire disparaître les bullets à la fin du combat.")]
    [SerializeField]
    internal bool clearBulletsOnEnd = true;
    
    [Header("Meta-progression")]
    [Tooltip("Compétence(s) en récompense du combat.")]
    [SerializeField]
    internal SkillData[] skillRewards;
    
    [Tooltip("Combat qui sont débloqués lorsque celui-ci est terminé.")]
    [SerializeField]
    internal FightData[] fightUnlocks;
    
    public FightDataInstance Instance(Action<int> animTriggerAction, Action<BulletSpawn> spawnAction, Action<int> paintEnemyAction)
        => new(this, animTriggerAction, spawnAction, paintEnemyAction);

    public Color FirstColor => levels[0].phase.color;
    
    public void OnDrawGizmos()
    {
        foreach (FightLevel level in levels)
        {
            level.phase.OnDrawGizmos();
        }
    }
}

public class FightDataInstance
{
    private int _currentLevelIndex;
    private readonly FightLevelInstance[] _levels;
    private float _waitTimer = 0f;
    private bool _clearBulletsOnEnd;
    private FloatCurveInstance _waitBetweenPhases;
    
    public FightDataInstance(FightData data, Action<int> animTriggerAction, Action<BulletSpawn> spawnAction, Action<int> paintEnemyAction)
    {
        _levels = new FightLevelInstance[data.levels.Length];
        for (int i = 0; i < _levels.Length; i++)
        {
            _levels[i] = data.levels[i].Instance(animTriggerAction, spawnAction, paintEnemyAction);
        }
        _currentLevelIndex = GetLevelIndex(1);
        _levels[_currentLevelIndex].Phase.Start();
        _waitBetweenPhases = data.waitBetweenPhases.Instance();
        _waitTimer = _waitBetweenPhases.Eval(0f);
        _clearBulletsOnEnd = data.clearBulletsOnEnd;
    }

    public void Tick(float enemyHealthFraction)
    {
        if (_waitTimer > 0f)
        {
            _waitTimer -= Game.DeltaTime;
            return;
        }
        
        int nextLevelIndex = GetLevelIndex(enemyHealthFraction);

        if (_currentLevelIndex != nextLevelIndex)
        {
            _levels[_currentLevelIndex].Phase.End();
            _currentLevelIndex = nextLevelIndex;
            _levels[_currentLevelIndex].Phase.Start();
            _waitTimer = _waitBetweenPhases.Eval(1 - enemyHealthFraction);
        }
        
        _levels[_currentLevelIndex].Phase.Tick();
    }

    private int GetLevelIndex(float enemyHealthRatio)
    {
        int levelIndex = -1;
        float lowestValidRatio = 2f;
        
        for (var i = 0; i < _levels.Length; i++)
        {
            if (enemyHealthRatio <= _levels[i].EnemyHealthFraction && lowestValidRatio > _levels[i].EnemyHealthFraction)
            {
                levelIndex = i;
                lowestValidRatio = _levels[i].EnemyHealthFraction;
            }
        }
        
        return levelIndex;
    }

    public void End()
    {
        // End last phase.
        _levels[_currentLevelIndex].Phase.End();
        
        if (_clearBulletsOnEnd) SkillManager.Instance.ClearBullets();
        
        Game.Instance.OnFightEnd();
    }

    public void ReRoll()
    {
        foreach (FightLevelInstance level in _levels)
        {
            level.Phase.ReRoll();
        }
    }
}

[Serializable]
public struct FightLevel
{
    [Tooltip("Phase.")]
    public FightPhase phase;

    [Tooltip("Fraction de la vie de l'ennemi auquel la phase se déclenche.")]
    [Range(0, 1)] public float enemyHealthFraction;

    public FightLevelInstance Instance(Action<int> animTriggerAction, Action<BulletSpawn> spawnAction, Action<int> paintEnemyAction)
        => new(this, animTriggerAction, spawnAction, paintEnemyAction);
}

public struct FightLevelInstance
{
    public readonly FightPhaseInstance Phase;
    public readonly float EnemyHealthFraction;

    public FightLevelInstance(FightLevel data, Action<int> animTriggerAction, Action<BulletSpawn> spawnAction, Action<int> paintEnemyAction)
    {
        Phase = data.phase.Instance(animTriggerAction, spawnAction, paintEnemyAction);
        EnemyHealthFraction = data.enemyHealthFraction;
    }
}