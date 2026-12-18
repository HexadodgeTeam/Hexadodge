using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

[SelectionBase]
public class Bullet : MonoBehaviour, IBulletTransformable
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private BoxCollider2D boxCollider;
    [SerializeField] private CircleCollider2D circleCollider;
    [SerializeField] private LayerMask triggerLayerMask;
    [SerializeField] private LayerMask wallLayerMask;
    [SerializeField] private string baseSortingLayer;
    [SerializeField] private string behindTerrainSortingLayer;
    [SerializeField] private float damageDisabledOpacityMultiplier = 0.25f;
    
    private const float BaseScaleFactor = 0.25f;
    [SerializeField] private BulletData _data;
    private BulletTransformInstance _transform;
    private BulletPropertiesInstance _properties;
    private BulletAnimationInstance _animation;
    private Pool<Bullet> _pool;
    private float _age;
    private float _lifetime;
    private float _t;
    private Coroutine _releaseRoutine;
    private bool _colliderOn;
    private bool _activeRenderer = true;
    private int _iteration; // De combien d'itérations d'explosion est issue cette bullet.
    private bool _dead;
    private bool _isBehindTerrain;
    private bool _disableDamage;
    
    // Bullet pattern variables.
    private (bool x, bool y) _mirror;

    private Collider2D ActiveCollider =>
        _data.properties.collider.shape == BulletProperties.Collider.Shape.Rectangle
            ? boxCollider
            : circleCollider;

    public void Init(Pool<Bullet> pool, BulletData data, (bool x, bool y) mirror, int iteration)
    {
        if (!FightTest.ModifyOnPlay && _data == data)
        {
            // If same data was already present on pooled object, just re-roll random values.
            _transform.ReRollTransform(this);
            _properties.ReRoll();
            _animation.ReRoll();
        }
        else
        {
            // If no data or different, init bullet.
            _data = data;
            _properties = _data.properties.Instance(EmitProjectiles);
            _transform = _data.transform?.Instance(this);
            _animation = _data.animation.Instance();
            _pool = pool;
            spriteRenderer.sprite = _data.animation.sprite;
            boxCollider.isTrigger = !data.properties.collider.isWall;
            circleCollider.isTrigger = !data.properties.collider.isWall;
            boxCollider.size = data.properties.collider.rectangleSize;
            circleCollider.radius = data.properties.collider.circleRadius;
            boxCollider.includeLayers = data.properties.collider.isWall ? wallLayerMask : triggerLayerMask;
            circleCollider.includeLayers = data.properties.collider.isWall ? wallLayerMask : triggerLayerMask;
            boxCollider.excludeLayers = data.properties.collider.isWall ? triggerLayerMask : wallLayerMask;
            circleCollider.excludeLayers = data.properties.collider.isWall ? triggerLayerMask : wallLayerMask;
            circleCollider.enabled = false;
            boxCollider.enabled = false;
            UpdateColliders();
        }

        _iteration = iteration;
        _mirror = mirror;
        spriteRenderer.flipX = _data.animation.inheritMirrorSprite && mirror.x;
        spriteRenderer.flipY = _data.animation.inheritMirrorSprite && mirror.y;
        _t = 0f;
        _age = 0f;
        UpdateTransform();
        UpdateAnimation();
        SetLayer(false);
        _lifetime = _properties.Lifetime;
        _releaseRoutine = StartCoroutine(ReleaseCoroutine());
        _dead = false;
        _disableDamage = false;
        
        foreach (BulletEmitterInstance emitter in _properties.Emitters)
        {
            emitter.Tick(_t, _lifetime);
        }
    }

    private IEnumerator ReleaseCoroutine()
    {
        yield return new WaitUntil(HasExpired);

        Die(BulletProperties.BulletDeathType.LifetimeEnd);
    }

    private void Update()
    {
        _age += Game.DeltaTime;
        _t = _age / _lifetime;

        UpdateColliders();
        UpdateAnimation();
        
        foreach (BulletEmitterInstance emitter in _properties.Emitters)
        {
            emitter.Tick(_t, _lifetime);
        }
    }

    private void FixedUpdate()
    {
        UpdateTransform();
    }

    private void UpdateAnimation()
    {
        if (!_activeRenderer) return;
        
        Color color = _animation.GetColor(_t);
        if (_disableDamage) color.a *= damageDisabledOpacityMultiplier;
        spriteRenderer.color = color;
        if (_data.animation.enableSpriteOverLifetime) spriteRenderer.sprite = _animation.GetSpriteOverLifetime(_t);
        if (_data.animation.enableOrderInLayer) spriteRenderer.sortingOrder = _animation.GetOrderInLayerOverLifetime(_t);
    }

    private void UpdateTransform()
    {
        (Vector2 position, float rotation, Vector2 scale) = _transform?.Transform(this, _t) 
                                                            ?? (Vector2.zero, 0f, Vector2.one);
        
        transform.Translate(position, Space.World);
        transform.Rotate(Vector3.forward, rotation);
        transform.localScale = new Vector3(scale.x * BaseScaleFactor, scale.y * BaseScaleFactor, 1f);
    }
    
    private void UpdateColliders()
    {
        bool colliderShouldBeOn = IsTangible();
        if (colliderShouldBeOn == _colliderOn) return;
        _colliderOn = colliderShouldBeOn;
        ActiveCollider.enabled = colliderShouldBeOn;
    }

    public void Die(BulletProperties.BulletDeathType deathType)
    {
        if (_dead) return;
        if (deathType == BulletProperties.BulletDeathType.Blocked && !_data.properties.destroyOnImpact)
        {
            _disableDamage = true;
            return;
        }
        if (_releaseRoutine != null) StopCoroutine(_releaseRoutine);

        if (_data.properties.explosionCondition.HasFlag(deathType))
        {
            EmitProjectiles(_properties.Explosion);
        }

        if (_data.properties.paintExplosion.HasFlag(deathType))
        {
            GridUtils.Circle(FillGrid.Instance.Paint, transform.position, _data.properties.paintExplosionRadius);
        }
            
        _pool.Release(this);
        _dead = true;
    }

    private void EmitProjectiles(BulletProperties.ExplosionInstance explosionInstance)
    {
        // Don't emit if max iteration.
        if (_properties.MaxIteration.Eval(_t) > -0.5 && _iteration >= _properties.MaxIteration.Eval(_t)) return;
        
        int bulletCount = explosionInstance.BulletCount.Eval(_t);
        float arc = explosionInstance.Arc.Eval(_t);
        float angleOffset = 
            explosionInstance.RotationOffset.Eval(_t) * _mirror.ToSign() + 
            explosionInstance.Data.direction switch 
            {
                BulletProperties.ExplosionDirection.BulletDirection => transform.eulerAngles.z,
                BulletProperties.ExplosionDirection.Player => Vector2.SignedAngle(Vector2.right,
                    Player.Pos + explosionInstance.TargetOffset.Eval(_t) - (Vector2)transform.position),
                BulletProperties.ExplosionDirection.Random => Random.Range(0f, 360f),
                BulletProperties.ExplosionDirection.World => Vector2.SignedAngle(Vector2.right,
                    explosionInstance.TargetOffset.Eval(_t) - (Vector2)transform.position),
                _ => throw new ArgumentOutOfRangeException()
            };
        for (int i = 0; i < bulletCount; i++)
        {
            float angle = bulletCount == 1 ? 0 : i * arc / (bulletCount - 1);
            float rotation = angle - arc / 2f + angleOffset;
            Bullet bullet = _pool.Spawn(transform.position, rotation);
            if (bullet) bullet.Init(_pool,
                explosionInstance.Data.bullets.Length > 0
                ? explosionInstance.Data.bullets.RandomElement()
                : _data,
                explosionInstance.Data.inheritMirror ? (_mirror.x, _mirror.y) : (false, false),
                _iteration + 1);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Collision(collision);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Collision(collision.otherCollider);
    }

    private void Collision(Collider2D playerCollider)
    {
        if (!IsTangible()) return;
		if (_data.properties.impactType == BulletProperties.ImpactType.None) return;
        
        IBulletCollidable col = playerCollider.GetComponent<IBulletCollidable>();
        
        if (!col.IsInvincible)
        {
            bool playerDied = false;
            bool destroyBullet = true;
            
            int amplifiedImpactPower = SkillManager.Instance.GetAmplifiedImpact(
                _data.properties.impactType,
                _properties.ImpactPower.Eval(_t));
            
            switch (_data.properties.impactType)
            {
                case BulletProperties.ImpactType.Damage:
                    playerDied = !_disableDamage && col.TakeDamage(amplifiedImpactPower, this);
                    break;
                case BulletProperties.ImpactType.Heal:
                    destroyBullet = col.Heal(amplifiedImpactPower);
                    break;
            }

            if (destroyBullet && _data.properties.destroyOnImpact)
            {
                StopCoroutine(_releaseRoutine);
                
                if (!playerDied) // Keep bullet alive if player death (for lose animation).
                    Die(BulletProperties.BulletDeathType.Impact);
            }
        }
    }

    private bool IsTangible()
    {
        return !_isBehindTerrain &&
               (_data.properties.collider.isWall ||
                _data.properties.impactType != BulletProperties.ImpactType.None) &&
               _age >= _data.properties.intangibleStart &&
               _age <= _lifetime - _data.properties.intangibleEnd;
    }
    
    private bool HasExpired() => _age > _lifetime;

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, transform.position + transform.right * 0.2f);
    }

    public void SetDeathLayer(float opacity)
    {
        _activeRenderer = false;
        spriteRenderer.sortingLayerName = "DeathBullet";
        Color bulletColor = spriteRenderer.color;
        bulletColor.a = opacity;
        spriteRenderer.color = bulletColor;
    }

    public (bool x, bool y) Mirror => _mirror;
    public Vector2 Forward => transform.right;
    public Vector2 Pos => transform.position;
    public void SetLayer(bool behindTerrain)
    {
        spriteRenderer.sortingLayerName = behindTerrain ? behindTerrainSortingLayer : baseSortingLayer;
        _isBehindTerrain = behindTerrain;
    }

    public void SetOrderInLayer(int orderInLayer)
    {
        spriteRenderer.sortingOrder = orderInLayer;
    }
}