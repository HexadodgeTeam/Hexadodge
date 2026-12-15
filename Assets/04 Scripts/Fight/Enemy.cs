using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private static readonly int Hit = Animator.StringToHash("Hit");

    [SerializeField] private Animator enemyAnimator;
    [SerializeField] private EnemyMatManager matManager;
    [SerializeField] private SpriteRenderer sr;
    
    private int _health;
    private float _healthRatio;
    private EnemyData _data;

    private int Health
    {
        get => _health;
        set
        {
            _health = Mathf.Clamp(value, 0, _data.maxHealth);
            HealthRatio = _health / (float)_data.maxHealth;
            UIManager.Instance.enemyHealthTextUI.text = $"{_health} / {_data.maxHealth}";

            if (_health <= 0)
            {
                Game.Instance.WinFight();
            }
        }
    }

    public float HealthRatio
    {
        get => _healthRatio;
        private set
        {
            _healthRatio = value;
            UIManager.Instance.enemyHealthUI.SetFraction(_healthRatio);
            UIManager.Instance.defeatScreenEnemyHealthUI.SetFraction(_healthRatio);
        }
    }

    public void Init(EnemyData data)
    {
        _data = data;
        Health = data.maxHealth;
        enemyAnimator.runtimeAnimatorController = data.animator;
        matManager.Init(data.material, false, true);
        sr.material = data.material;
    }

    public void TakeDamage(int amount)
    {
        Health -= amount;
        enemyAnimator.SetTrigger(Hit);
    }

    public void TriggerAnim(int hash)
    {
        enemyAnimator.SetTrigger(hash);
    }

    public void MatPaint(int colorIndex)
    {
        matManager.Paint(colorIndex);
    }

    public float PreviewHealthRatio(int attackPower)
    {
        return Mathf.Clamp(_health - attackPower, 0, _data.maxHealth) / (float)_data.maxHealth;
    }
}
