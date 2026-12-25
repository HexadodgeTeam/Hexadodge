using System;
using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IBulletCollidable
{
    private static readonly int IFrames = Animator.StringToHash("IF");
    private static readonly int Enable = Animator.StringToHash("Enable");
    private static readonly int Break = Animator.StringToHash("Break");
    private static readonly int Disable = Animator.StringToHash("Disable");

    [SerializeField] private Animator playerAnimator;
    [SerializeField] private Animator shieldAnimator;
    [SerializeField] private SmallHealthUI smallHealthUI;
    [SerializeField] private float shieldDisableMarge = 0.2f;
    [SerializeField] private bool iFramesOnShieldBreak = true;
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
    private bool _shieldActive;
    private Coroutine _shieldCoroutine;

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
        _data = data;
        Health = MaxHealth;
    }

    public void SetColor(Color color)
    {
        _color = color;
        UIManager.Instance.healthUI?.Refresh(_health, _color);
        smallHealthUI.SetColor(color);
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

        if (_shieldActive)
        {
            BreakShield();
            return false;
        }
        
        if (SoundManager.Instance != null) SoundManager.Instance.PlaySound("Hit");
        PlayerState.Instance.gameData.vibrations.playerHit.Vibrate();
        
        UIManager.Instance.OnHit();
        int oldHealth = Health;
        Health -= amount;
        smallHealthUI.OnHealthChange(oldHealth, Health, true);
        
        EnableInvincibility();
        
        if (_health <= 0)
        {
            Die(bullet);
        }
        
        return Health <= 0;
    }

    public bool Heal(int amount)
    {
        UIManager.Instance.OnHeal();
        int oldHealth = Health;
        Health += amount;
        smallHealthUI.OnHealthChange(oldHealth, Health, false);

        return true;
    }

    public void RegisterDeathAction(Action<Bullet> action)
    {
        _onDeath += action;
    }

    private void Die(Bullet bullet)
    {
        _onDeath?.Invoke(bullet);
    }

    private void EnableInvincibility()
    {
        _invincibilityTimer = _data.invincibilityCooldown;
    }

    #region Shield
    
    public void EnableShield(float time)
    {
        _shieldActive = true;
        shieldAnimator.SetTrigger(Enable);
        
        if (_shieldCoroutine != null) StopCoroutine(_shieldCoroutine);
        _shieldCoroutine = StartCoroutine(ShieldCoroutine(time));
    }

    private IEnumerator ShieldCoroutine(float time)
    {
        float start = Game.ScaledTime;

        yield return new WaitWhile(() => Game.ScaledTime <= start + time - shieldDisableMarge);
        
        // Disable shield visually.
        shieldAnimator.SetTrigger(Disable);
        
        yield return new WaitWhile(() => Game.ScaledTime <= start + time);
        
        // Truly disable shield.
        _shieldActive = false;
    }

    private void BreakShield()
    {
        StopCoroutine(_shieldCoroutine);
        _shieldActive = false;
        shieldAnimator.SetTrigger(Break);

        if (iFramesOnShieldBreak)
            EnableInvincibility();
    }
    
    #endregion
}