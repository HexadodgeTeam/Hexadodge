using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class WheelScroller : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Tooltip("Direction du glissement qui fait avancer la roue. Inverser si besoin.")]
    public Vector2 swipeDirection = Vector2.up;

    [Tooltip("Sensibilité : distance de glissement pour avancer d'un élément.")]
    public float pixelsPerItem = 100f;

    [Tooltip("Élan après un flick.")] public float flickTime = 0.15f;

    [Tooltip("Temps pour se caler sur un élément.")]
    public float snapTime = 0.12f;

    [Tooltip("Tirage élastique maximal aux extrémités.")]
    public float overscroll = 2f;

    public event Action DragStarted;

    private int _itemCount;
    private float _raw;
    private float _target;
    private float _velocity;
    private float _swipeSpeed;
    private float _lastMove;
    private bool _dragging;

    public float Position { get; private set; }
    public bool IsSettled => !_dragging && Mathf.Abs(Position - _target) < 0.05f;

    public int ItemCount
    {
        get => _itemCount;
        set
        {
            _itemCount = value;
            _target = Mathf.Clamp(_target, 0f, Max);
        }
    }

    private float Max => Mathf.Max(0, _itemCount - 1);

    public bool IsCenteredOn(int index) => IsSettled && Mathf.RoundToInt(Position) == index;

    public void ScrollTo(int index) => _target = Mathf.Clamp(index, 0f, Max);

    public void OnBeginDrag(PointerEventData eventData)
    {
        _dragging = true;
        _raw = Position;
        _swipeSpeed = 0f;
        DragStarted?.Invoke();
    }

    public void OnDrag(PointerEventData eventData)
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        float scale = canvas != null ? canvas.scaleFactor : 1f;
        float delta = Vector2.Dot(eventData.delta, swipeDirection.normalized) / (pixelsPerItem * scale);

        _raw += delta;
        _swipeSpeed = delta / Mathf.Max(Time.unscaledDeltaTime, 0.001f);
        _lastMove = Time.unscaledTime;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _dragging = false;
        if (Time.unscaledTime - _lastMove > 0.1f) _swipeSpeed = 0f; // le doigt s'est arrêté avant

        _velocity = _swipeSpeed;
        ScrollTo(Mathf.RoundToInt(_raw + _swipeSpeed * flickTime));
    }

    private void Update()
    {
        if (!_dragging)
            Position = Mathf.SmoothDamp(Position, _target, ref _velocity, snapTime,
                Mathf.Infinity, Time.unscaledDeltaTime);
        else if (_raw < 0f)
            Position = -Band(-_raw);
        else if (_raw > Max)
            Position = Max + Band(_raw - Max);
        else
            Position = _raw;
    }

    private void OnDisable()
    {
        _dragging = false;
        _velocity = 0f;
        ScrollTo(Mathf.RoundToInt(Position));
    }

    private float Band(float over) => overscroll * over / (over + overscroll);
}