using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

[CreateAssetMenu(fileName = "P_Name", menuName = "Scriptable Objects/Fight/Phase")]
public class FightPhase : ScriptableObject, IGizmosDrawer
{
    [Tooltip("La période utilisée pour les curves de la phase. Doit être supérieure à 0.\n" +
             "Utiliser une courbe ici n'a aucun effet.")]
    [SerializeField] internal FloatCurve period = 20f;
    
    [Tooltip("Les séquences qui se succèdent jusqu'à la prochaine phase.")]
    [SerializeField] internal PatternSequence[] sequences;
    
    [Tooltip("Ces séquences ne se jouent qu'une seule fois.")]
    [SerializeField] internal PatternSequence[] oneTimeSequences;
    
    [Tooltip("Est-ce que ces séquences se jouent au début ?")]
    [SerializeField] internal bool oneTimeSequencesOnStart;

    [Tooltip("Si les séquences s'enchaînent de manière aléatoire.")]
    [SerializeField] internal bool randomOrder = true;

    [Tooltip("Si randomOrder est activé, est-ce que les séquences se jouent par cycle (toutes les séquences se jouent" +
             " avant qu'une répétition puisse avoir lieu.")]
    [SerializeField] internal bool randomCycle = false;
    
    [Tooltip("Supposant que Random Order = true, si une même séquence peut s'enchaîner plus d'une fois d'affilée.")]
    [SerializeField] internal bool randomSequenceCanRepeat = false;
    
    [Tooltip("Faire disparaître les bullets à la fin de la phase.")]
    [SerializeField] internal bool clearBulletsOnEnd;

    [Tooltip("Durée d'attente entre 2 séquences.\n" +
             "Utiliser une courbe ici n'a aucun effet.")]
    [SerializeField] internal FloatCurve waitBetweenSequence = 0.5f;

    [Header("Visual")]
    [Tooltip("Couleur du joueur lors de la phase.")]
    [SerializeField] internal Color color = Color.white;
    
    [Tooltip("Dégradé de la peinture lors de la phase.")]
    [SerializeField] internal Gradient gradient;
    
    [Tooltip("Indices des couleurs à activer sur l'ennemi à la fin de la phase.")]
    [SerializeField] internal List<int> enemyColorIndices;

    public FightPhaseInstance Instance(Action<int> animTriggerAction, Action<BulletSpawn> spawnAction, Action<int> paintEnemyAction)
        => new(this, animTriggerAction, spawnAction, paintEnemyAction);

    public void OnDrawGizmos()
    {
        foreach (PatternSequence sequence in sequences)
        {
            sequence?.OnDrawGizmos();
        }

        if (oneTimeSequences == null) return;
        foreach (PatternSequence sequence in oneTimeSequences)
        {
            sequence?.OnDrawGizmos();
        }
    }
}

public class FightPhaseInstance
{
    private readonly FightPhase _data;

    private readonly PatternSequenceInstance[] _allSequences;
    private readonly int _normalCount;
    private readonly bool[] _consumed;
    private readonly Action<int> _paintEnemyAction;

    private readonly Queue<int> _startQueue = new();
    private readonly List<int> _cycle = new();
    private readonly List<int> _candidates = new();

    private int _orderCursor;
    private int _lastSequenceIndex = -1;
    private int _currentSequenceIndex;

    // Curves.
    private FloatCurveInstance _periodInstance;
    private FloatCurveInstance _waitBetweenSequenceInstance;

    // Phase timing.
    private float _phaseStart = 0f;
    private float _phaseTime;
    private float _waitTimer = 0f;
    private bool _isWaiting = true;

    public FightPhaseInstance(FightPhase data,
        Action<int> animTriggerAction, Action<BulletSpawn> spawnAction, Action<int> paintEnemyAction)
    {
        _data = data;
        _paintEnemyAction = paintEnemyAction;

        _normalCount = _data.sequences.Length;
        int oneTimeCount = _data.oneTimeSequences?.Length ?? 0;

        _allSequences = new PatternSequenceInstance[_normalCount + oneTimeCount];
        _consumed = new bool[_allSequences.Length];

        for (int i = 0; i < _normalCount; i++)
        {
            _allSequences[i] = _data.sequences[i].Instance(animTriggerAction, spawnAction);
        }
        if (_data.oneTimeSequences != null)
        {
            for (int i = 0; i < oneTimeCount; i++)
            {
                _allSequences[_normalCount + i] = _data.oneTimeSequences[i].Instance(animTriggerAction, spawnAction);
            }
        }

        _periodInstance = _data.period.Instance();
        _waitBetweenSequenceInstance = _data.waitBetweenSequence.Instance();

        if (_data.oneTimeSequencesOnStart) BuildStartQueue();
        _currentSequenceIndex = PickNext();
    }

    public void Start()
    {
        Game.Instance.SetColor(_data.color, _data.gradient);
        PlayerState.Instance.SetAccentColor(_data.color);
        _phaseStart = Game.ScaledTime;
        _phaseTime = 0f;
    }
    
    public void Tick()
    {
        if (_waitTimer > 0f)
        {
            _waitTimer -= Game.DeltaTime;
        }
        else
        {
            if (_currentSequenceIndex < 0) return; // Nothing left to play.

            _phaseTime = Game.ScaledTime - _phaseStart;
            float time01 = Mathf.Clamp01(_phaseTime / _periodInstance);
        
            PatternSequenceInstance currentSequence = _allSequences[_currentSequenceIndex];
        
            if (_isWaiting)
            {
                currentSequence.Start();
                _isWaiting = false;
            }
            
            currentSequence.Tick(time01);
            if (currentSequence.Ended(time01))
            {
                currentSequence.End();
                _isWaiting = true;
                _waitTimer = _waitBetweenSequenceInstance.Eval(time01);
                currentSequence.ReRoll();

                _lastSequenceIndex = _currentSequenceIndex;
                _currentSequenceIndex = PickNext();
            }
        }
    }

    public void End()
    {
        PatternSequenceInstance currentSequence = _allSequences[_currentSequenceIndex];
        currentSequence.End();
        
        if (_data.clearBulletsOnEnd) SkillManager.Instance.ClearBullets();

        // Enable matching materials on enemy.
        foreach (int i in _data.enemyColorIndices)
        {
            _paintEnemyAction.Invoke(i);
        }
        
        Game.Instance.OnPhaseEnd();
    }

    public void ReRoll()
    {
        foreach (PatternSequenceInstance sequence in _allSequences)
        {
            sequence.ReRoll();
        }
        _periodInstance.ReRoll();
        _waitBetweenSequenceInstance.ReRoll();
    }
    
    // Returns the index of the next sequence to play (-1 if none).
    private int PickNext()
    {
        // One-time sequences required on start come first.
        if (_startQueue.Count > 0) return _startQueue.Dequeue();

        if (!_data.randomOrder) return PickOrdered();
        return _data.randomCycle ? PickFromCycle() : PickRandom();
    }

    private void BuildStartQueue()
    {
        _candidates.Clear();
        
        for (int i = _normalCount; i < _allSequences.Length; i++)
        {
            _candidates.Add(i);
        }

        // Shuffle if order is random.
        if (_data.randomOrder) Shuffle(_candidates);

        foreach (int index in _candidates)
        {
            _startQueue.Enqueue(index);
        }
    }

    private bool IsAvailable(int index)
    {
        if (index < _normalCount) return true;
        
        return !_data.oneTimeSequencesOnStart && !_consumed[index];
    }

    private int Take(int index)
    {
        if (index >= _normalCount) _consumed[index] = true;
        
        return index;
    }

    private void CollectAvailable(List<int> into)
    {
        into.Clear();
        for (int i = 0; i < _allSequences.Length; i++)
        {
            if (IsAvailable(i)) into.Add(i);
        }
    }

    private int PickOrdered()
    {
        int total = _allSequences.Length;
        
        for (int i = 0; i < total; i++)
        {
            int index = _orderCursor;
            _orderCursor = (_orderCursor + 1) % total;
            
            if (IsAvailable(index))
                return Take(index);
        }
        
        return -1;
    }

    private int PickRandom()
    {
        CollectAvailable(_candidates);
        
        if (_candidates.Count == 0) return -1;

        if (!_data.randomSequenceCanRepeat && _candidates.Count > 1)
        {
            _candidates.Remove(_lastSequenceIndex);
        }

        return Take(_candidates[Random.Range(0, _candidates.Count)]);
    }

    private int PickFromCycle()
    {
        if (_cycle.Count == 0) RefillCycle();
        if (_cycle.Count == 0) return -1;

        int last = _cycle.Count - 1;
        int index = _cycle[last];
        
        _cycle.RemoveAt(last);
        
        return Take(index);
    }

    private void RefillCycle()
    {
        CollectAvailable(_cycle);
        Shuffle(_cycle);

        int next = _cycle.Count - 1;
        if (!_data.randomSequenceCanRepeat && next > 0 && _cycle[next] == _lastSequenceIndex)
        {
            int swap = Random.Range(0, next);
            (_cycle[next], _cycle[swap]) = (_cycle[swap], _cycle[next]);
        }
    }

    private static void Shuffle(List<int> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}