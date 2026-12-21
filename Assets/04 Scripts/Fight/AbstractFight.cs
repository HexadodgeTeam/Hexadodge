using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public abstract class AbstractFight : MonoBehaviour
{
    private static readonly int[] HitTriggers =
    {
        Animator.StringToHash("Level_1"),
        Animator.StringToHash("Level_2"),
        Animator.StringToHash("Level_3")
    };
    
    [Header("References")]
    [SerializeField] protected BulletSpawner bulletSpawner;
    [SerializeField] protected Player player;
    [SerializeField] protected Enemy enemy;
    [SerializeField] private SpriteRenderer attackFade;
    [SerializeField] private TMP_Text damageText;
    
    [Header("Attack")]
    [SerializeField] private float attackDelay;
    [SerializeField] private Animator attackFx;
    [SerializeField] private List<SpriteRenderer> attackFxSprites;
    [SerializeField] private List<ParticleSystem> attackFxParticleSystems;
    [SerializeField] private UnityEvent attackEvent;
    [SerializeField] private Color attackFadeColor;
    [SerializeField] private float slowdownMaxTime = 5f;
    
    private FightParameters _parameters;
    private int _attackBonus = 0;

    public void Init(FightParameters parameters)
    {
        _parameters = parameters;
    }
    
    public abstract void SetFight(FightData fightData);

    public abstract FightData GetFight();

    public abstract void WinFight();

    public void SetAttackColor(Color color)
    {
        StartCoroutine(SetAttackColorCoroutine(color));
    }

    public void AddAttackBonus(int value)
    {
        _attackBonus += value;
    }

    public void ResetAttackBonus()
    {
        _attackBonus = 0;
    }

    private IEnumerator SetAttackColorCoroutine(Color color)
    {
        // Wait for attack vfx animation to end.
        yield return new WaitForSeconds(0.8f);
        
        foreach (SpriteRenderer fxSprite in attackFxSprites)
        {
            fxSprite.color = color;
        }

        foreach (ParticleSystem fxParticleSystem in attackFxParticleSystems)
        {
            ParticleSystem.MainModule main = fxParticleSystem.main;
            main.startColor = color;
        }
    }

    public void RefreshAttackPreview(int skillIndex)
    {
        if (skillIndex == -1)
        {
            UIManager.Instance.enemyHealthPreviewUI.RefreshPreview(enemy.HealthRatio);
            return;
        }
        
        int attackPower = _parameters.attackPowers[skillIndex] + _attackBonus;
        float healthRatioAfterAttack = enemy.PreviewHealthRatio(attackPower);
        
        UIManager.Instance.enemyHealthPreviewUI.RefreshPreview(enemy.HealthRatio, healthRatioAfterAttack);
    }
    
    public bool TryAttack(int skillIndex)
    {
        attackFx.SetTrigger(HitTriggers[skillIndex]);
        attackEvent.Invoke();
        int attackPower = _parameters.attackPowers[skillIndex] + _attackBonus;
        if (damageText) damageText.text = $"-{attackPower}";
        UIManager.Instance.OnAttack();
        FillGrid.Instance.Active = false;
        StartCoroutine(AttackCoroutine(attackPower));
        StartCoroutine(AttackSlowdownCoroutine());

        return true;
    }

    private IEnumerator AttackCoroutine(int damage)
    {
        yield return new WaitForSeconds(attackDelay);
        
        enemy.TakeDamage(damage);
        PlayerState.Instance.gameData.vibrations.enemyHit.Vibrate();
        
        RefreshAttackPreview(-1);
        UIManager.Instance.enemyHealthFillAnimation.ToFillTarget();
        
        yield return null;
        if (Game.Instance.IsInFight)
        {
            FillGrid.Instance.Active = true;
            player.FillRangeAnimation = 0f;
            player.SmoothRangeMultiplier(1f, 0.8f, false);
        }
    }

    private IEnumerator AttackSlowdownCoroutine()
    {
        float t = 0f;

        while (t < _parameters.attackSlowdownInDuration)
        {
            t += Time.deltaTime;
            float t01 = t / _parameters.attackSlowdownInDuration;
            
            Game.TimeScale = Mathf.LerpUnclamped(1f, _parameters.attackSlowdownTimeScale,
                _parameters.attackSlowdownIn.Evaluate(t01));
            attackFade.color = Color.LerpUnclamped(Color.clear, attackFadeColor, t01);

            yield return null;
        }

        float attackTime = Time.time;
        yield return new WaitUntil(() => PlayerRetookControl() || Time.time - attackTime >= slowdownMaxTime);

        t = 0f;

        while (t < _parameters.attackSlowdownOutDuration)
        {
            t += Time.deltaTime;
            float t01 = t / _parameters.attackSlowdownOutDuration;

            Game.TimeScale = Mathf.LerpUnclamped(_parameters.attackSlowdownTimeScale, 1f,
                _parameters.attackSlowdownOut.Evaluate(t01));
            attackFade.color = Color.LerpUnclamped(attackFadeColor, Color.clear, t01);

            yield return null;
        }

        Game.TimeScale = 1f;
        attackFade.color = Color.clear;
    }

    private static bool PlayerRetookControl()
    {
        return PlayerInputHandler.PlayerTookControl;
    }

    public abstract void SetTransfer();
}