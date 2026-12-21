using UnityEngine;
using UnityEngine.InputSystem;

public class FightTest : AbstractFight
{
    public static bool ModifyOnPlay = false;
    
    [Header("Parameters")]
    [Tooltip("Scriptable à tester. Peut être BulletData, BulletPattern, PatternSequence, FightPhase ou FightData.")]
    [SerializeField] private ScriptableObject testData;
    [SerializeField] private float basePeriod = 5f;
    [SerializeField] private bool debugOneAtATime = false;
    [SerializeField] private InputAction reset;
    
    [Header("If not FightData")]
    [SerializeField] private FightData context;

    [Header("If not (FightData or FightPhase)")]
    [SerializeField] private Color color = Color.white;
    [SerializeField] private Gradient gradient;
    
    [Header("If BulletData")]
    [SerializeField] private float bulletSpawnInterval = 0.3f;
    [SerializeField] private Vector3 bulletSpawnPos;
    [SerializeField] private float bulletRotation;
    [SerializeField] private bool mirrorX;
    [SerializeField] private bool mirrorY;
    
    [Header("References")]
    [SerializeField] private GameObject arena;

    private float _bulletSpawnTimer = 0f;
    private BulletPatternInstance _bulletPatternInstance;
    private PatternSequenceInstance _patternSequenceInstance;
    private FightPhaseInstance _fightPhaseInstance;
    private FightDataInstance _fightInstance;

    private void Awake()
    {
        ModifyOnPlay = true;
    }
    
    private void Start()
    {
        Refresh();
        reset.Enable();
        
        Init();

        if (testData is not FightData && testData is not FightPhase) Game.Instance.SetColor(color, gradient);
    }
    
    private void Init()
    {
        FightData data = testData as FightData ?? context;
        
        enemy.Init(data.enemy);
        
        UIManager.Instance.SetLevelTitle(data.title);
        if (data.arenaPrefab)
        {
            Destroy(arena);
            arena = Instantiate(data.arenaPrefab, transform);
        }
        if (data.borderPrefab) UIManager.Instance.SetArenaMask(data.borderPrefab);
        if (data.gridPrefab) FillGrid.Instance.SetGrid(data.gridPrefab, data.gridFillCount);
        if (!Mathf.Approximately(data.healthUiY, -1)) UIManager.Instance.healthUI.SetPosY(data.healthUiY);
    
        UIManager.Instance.OnFightStart();
    }
    
    private void Refresh()
    {
        switch (testData)
        {
            case BulletPattern bulletPattern:
                _bulletPatternInstance = bulletPattern.Instance(SpawnBullet);
                break;
            case PatternSequence patternSequence:
                _patternSequenceInstance = patternSequence.Instance(TriggerEnemyAnim, SpawnBullet);
                _patternSequenceInstance.Start();
                break;
            case FightPhase fightPhase:
                _fightPhaseInstance = fightPhase.Instance(TriggerEnemyAnim, SpawnBullet, enemy.MatPaint);
                _fightPhaseInstance.Start();
                break;
            case FightData fightData:
                _fightInstance = fightData.Instance(TriggerEnemyAnim, SpawnBullet, enemy.MatPaint);
                break;
        }
    }

    private void Update()
    {
        if (reset.WasPressedThisFrame())
        {
            bulletSpawner.ClearBullets();
            Refresh();
        }

        switch (testData)
        {
            case BulletData bulletData:
                _bulletSpawnTimer += Game.DeltaTime;
        
                if (_bulletSpawnTimer >= bulletSpawnInterval && !(debugOneAtATime && bulletSpawner.HasBulletSpawned()))
                {
                    SpawnBullet(new BulletSpawn(bulletData, bulletSpawnPos, bulletRotation, (mirrorX, mirrorY)));
                    _bulletSpawnTimer -= bulletSpawnInterval;
                }

                break;
            case BulletPattern:
                _bulletSpawnTimer += Game.DeltaTime;
        
                _bulletPatternInstance.Tick(_bulletSpawnTimer / basePeriod);
            
                if (_bulletSpawnTimer >= basePeriod)
                {
                    _bulletSpawnTimer = 0f;
                }

                break;
            case PatternSequence:
                _bulletSpawnTimer += Game.DeltaTime;
                
                _patternSequenceInstance.Tick(_bulletSpawnTimer / basePeriod);
                
                if (_patternSequenceInstance.Ended(_bulletSpawnTimer / basePeriod))
                    _patternSequenceInstance.ReRoll();
                
                if (_bulletSpawnTimer >= basePeriod)
                {
                    _bulletSpawnTimer = 0f;
                }
                
                break;
            case FightPhase:
                _fightPhaseInstance.Tick();
                break;
            case FightData:
                _fightInstance.Tick(enemy.HealthRatio);
                break;
        }
    }

    private void SpawnBullet(BulletSpawn data) => bulletSpawner.SpawnBullet(data);
    private void TriggerEnemyAnim(int hash) => enemy.TriggerAnim(hash);

    private void OnDrawGizmos()
    {
        switch (testData)
        {
            case BulletData:
                // Draw spawn point and rotation gizmo.
                Gizmos.color = Color.red;
                Gizmos.DrawSphere(bulletSpawnPos, 0.05f);
                Gizmos.color = Color.blue;
                Quaternion rotation = Quaternion.Euler(0, 0, bulletRotation);
                Vector3 direction = rotation * Vector3.right;
                Gizmos.DrawRay(bulletSpawnPos, direction * 0.5f);
                break;
            case IGizmosDrawer gizmosDrawer:
                gizmosDrawer.OnDrawGizmos();
                break;
        }
    }

    public override void SetFight(FightData fightData)
    {
        testData = fightData;
    }

    public override FightData GetFight()
    {
        return testData as FightData;
    }

    public override void WinFight()
    {
        UIManager.Instance.WinSeries();
    }

    public override void SetTransfer()
    {
        
    }
}