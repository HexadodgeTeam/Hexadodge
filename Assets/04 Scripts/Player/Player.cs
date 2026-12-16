using System;
using System.Collections;
using UnityEngine;

[SelectionBase]
[RequireComponent(typeof(PlayerMovement))]
public class Player : MonoBehaviour
{
    private static readonly int Death = Animator.StringToHash("Death");
    
    public static Vector2 Pos;
    public static Vector2 Delta;

    [SerializeField] private PlayerData data;
    [SerializeField] private new SpriteRenderer renderer;
    [SerializeField] private PlayerInputHandler inputHandler;
    [SerializeField] private PlayerHealth health;
    [SerializeField] private Animator animator;
    [SerializeField] private AnimationCurve fillExpandCurve;

    private Action<Vector3Int> _paint;
    private Coroutine _smoothRangeCoroutine;

    public float FillRangeMultiplier { get; set; } = 1f;
    public float FillRangeAnimation { get; set; } = 1f;

    private void Start()
    {
        InitPaintAction();
        GetComponent<PlayerMovement>().Init(data.movementData);
        health.Init(data.healthData);
        health.RegisterDeathAction(OnDeath);
    }

    public void InitPaintAction()
    {
        _paint = FillGrid.Instance.Paint;
    }

    private void FixedUpdate()
    {
        Delta = (Vector2)transform.position - Pos;
        Pos = transform.position;
        PaintCircle(data.fillRange * FillRangeMultiplier * FillRangeAnimation);
    }

    public void UpdateColor(Color color)
    {
        renderer.color = color;
        health.SetColor(color);
    }
    
    public void PaintCircle(float radius)
    {
        if (!FillGrid.Instance.Active) return;
        
        _paint.Circle(transform.position, radius);
    }

    public void Teleport(Vector2 position)
    {
        inputHandler.Teleport(position);
        Pos = position;
    }

    public void TriggerAnim(int triggerHash)
    {
        animator.SetTrigger(triggerHash);
    }

    private void OnDeath(Bullet bullet)
    {
        UIManager.Instance.Lose(this, bullet);
    }

    public void SetDeathLayer()
    {
        renderer.sortingLayerName = "DeathPlayer";
    }

    public void SmoothRangeMultiplier(float target, float time, bool skill)
    {
        if (_smoothRangeCoroutine != null) StopCoroutine(_smoothRangeCoroutine);
        
        _smoothRangeCoroutine = StartCoroutine(SmoothRangeCoroutine(target, time, skill));
    }

    private IEnumerator SmoothRangeCoroutine(float target, float time, bool skill)
    {
        float t = 0f;
        float start = skill ? FillRangeMultiplier : FillRangeAnimation;
        
        while (t < time)
        {
            t += Game.DeltaTime;

            if (skill)
                FillRangeMultiplier = Mathf.LerpUnclamped(start, target, fillExpandCurve.Evaluate(t / time));
            else
                FillRangeAnimation = Mathf.LerpUnclamped(start, target, fillExpandCurve.Evaluate(t / time));
            
            yield return null;
        }
        
        if (skill)
            FillRangeMultiplier = target;
        else
            FillRangeAnimation = target;
    }
}