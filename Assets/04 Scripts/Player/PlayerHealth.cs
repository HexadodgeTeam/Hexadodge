using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    private static readonly int IFrames = Animator.StringToHash("IF");
    
    [SerializeField] private Animator playerAnimator;
    [Serializable]
    public class Data
    {
        public int maxHealth = 3;
        public float invincibilityCooldown = 1;
    }

    private Data _data;

    public int _health;
    private float _invincibilityTimer = 0f;
    private Color _color;
    private Action<Bullet> _onDeath;

    public int MaxHealthBonus { get; set; } = 0;
    private int MaxHealth => _data.maxHealth + MaxHealthBonus;
    public bool IsInvincible => _invincibilityTimer > 0f;
    private int Health
    {
        get => _health;
        set
        {
            _health = Mathf.Clamp(value, 0, MaxHealth);
            UIManager.Instance.healthUI?.Refresh(_health, _color);
        }
    }

    public void Init(Data data)
    {
        Debug.Log("POPPPPPPP");
        _data = data;
        Health = MaxHealth;
    }

    public void SetColor(Color color)
    {
        _color = color;
        UIManager.Instance.healthUI?.Refresh(_health, _color);
    }

    private void Update()
    {
        if (_invincibilityTimer > 0f)
        {
            playerAnimator.SetBool(IFrames, true);
            _invincibilityTimer -= Game.DeltaTime;
        }
        else
        {
            playerAnimator.SetBool(IFrames, false);
        }
    }

    public bool TakeDamage(int amount, Bullet bullet)
    {
        if (IsInvincible) return false;
        
        if (SoundManager.Instance != null) SoundManager.Instance.PlaySound("Hit");
        
        UIManager.Instance.OnHit();
        Health -= amount;
        
        _invincibilityTimer = _data.invincibilityCooldown;
        
        if (_health <= 0)
        {
            Die(bullet);
        }
        
        return Health <= 0;
    }

    public void Heal(int amount)
    {
        Health += amount;
    }

    public void RegisterDeathAction(Action<Bullet> action)
    {
        _onDeath += action;
    }

    private void Die(Bullet bullet)
    {
        _onDeath?.Invoke(bullet);
    }
}