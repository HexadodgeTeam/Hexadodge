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

    public bool IsInvincible => _invincibilityTimer > 0f;
    private int Health
    {
        get => _health;
        set
        {
            _health = Mathf.Clamp(value, 0, _data.maxHealth);
            UIManager.Instance.healthUI?.Refresh(_health, _color);
            
            if (_health <= 0)
            {
                Die();
            }
        }
    }

    public void Init(Data data)
    {
        _data = data;
        Health = _data.maxHealth;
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

    public void TakeDamage(int amount)
    {
        
        if (IsInvincible) return;
        if(SoundManager.Instance!=null)SoundManager.Instance.PlaySound("Hit");
        
        UIManager.Instance.OnHit();
        Health -= amount;
        
        _invincibilityTimer = _data.invincibilityCooldown;
    }

    public void Heal(int amount)
    {
        Health += amount;
    }

    private void Die()
    {
        UIManager.Instance.GameOver(false);
    }
}