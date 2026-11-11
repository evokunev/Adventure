using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Enemy : MonoBehaviour
{
    [SerializeField] public EnemyParam _enemyParam;
    [SerializeField] private Pathander _pathfinder;
    private PlayerConrtoller _playerConrtoller;
    private LayerMask _layerMask;
    // Параметры врага
    private float _detectionRange = 10f;
    public float _attackRange = 2.5f;
    private float _chaseSpeed = 3f;
    private int _currentHealth;

    // Переменные для движения по пути A*
    private List<Node> _currentPath;
    private float _pathTimer;

    // Слой врага
    [SerializeField] private LayerMask playerLayer;
    public Animator _animator;
    public Rigidbody2D _rb { get; private set; }
    public bool _isRunning_enemy = false;
    private SpriteRenderer _spriteRender;

    // FSM
    private StateMachine _stateMachine;
    private EnemyState _enemyState { get; set; }
    public IdleState idleState { get; set; }
    public ChasingState chasingState { get; set; }
    public AttackingState attackingState;


    void Awake()
    {
        _animator = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody2D>();
        _stateMachine = new StateMachine();
        _spriteRender = GetComponent<SpriteRenderer>();
        _playerConrtoller = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerConrtoller>();
        _layerMask = LayerMask.GetMask("Player");

        _enemyState = new EnemyState(this, _stateMachine);
        idleState = new IdleState(this, _stateMachine);
        chasingState = new ChasingState(this, _stateMachine);
        attackingState = new AttackingState(this, _stateMachine);

        if (_pathfinder == null)
            _pathfinder = Object.FindFirstObjectByType<Pathander>();
        _stateMachine.Initialized(idleState);
        Debug.Log("Enemy FSM initialized with IdleState");
        _currentHealth = _enemyParam.currentHealth;
    }

    public bool IsPlayerInDetectionRange()
    {
        Player player = _playerConrtoller.GetComponent<Player>();
        if (player == null || player._isDead) return false;
        float distanceToPlayer = Vector2.Distance(transform.position, player.transform.position);
        return distanceToPlayer <= _detectionRange;
    }

    public bool IsPlayerInAttackRange()
    {
        Player player = _playerConrtoller.GetComponent<Player>();
        if (player == null || player._isDead) return false;
        float distanceToPlayer = Vector2.Distance(transform.position, player.transform.position);
        return distanceToPlayer <= _attackRange;
    }

    public void MoveTowardsPlayer()
    {
        if (_playerConrtoller == null || _pathfinder == null) return;

        if (_currentPath == null || _currentPath.Count == 0)
        {
            _pathTimer -= Time.deltaTime;
            if (_pathTimer <= 0f)
            {
                _pathTimer = 0.2f;
                _currentPath = _pathfinder.FindPath(transform.position, _playerConrtoller.transform.position);
            }
            _rb.linearVelocity = Vector2.zero;
            _isRunning_enemy = false;
            return;
        }

        Vector3 targetPos = _currentPath[0].worldpos;

        if (Vector2.Distance(transform.position, targetPos) < 0.1f)
        {
            _currentPath = _pathfinder.FindPath(transform.position, _playerConrtoller.transform.position);

            if (_currentPath == null || _currentPath.Count == 0)
            {
                _rb.linearVelocity = Vector2.zero;
                _isRunning_enemy = false;
                return;
            }
            targetPos = _currentPath[0].worldpos;
        }

        Vector2 direction = (targetPos - transform.position).normalized;
        _rb.linearVelocity = direction * _chaseSpeed;
        _isRunning_enemy = true;

        if (direction.x != 0)
            _spriteRender.flipX = direction.x < 0;
    }

    void Update()
    {
        _stateMachine.Update();
    }

    public void TakeDamage(int damage)
    {
        _currentHealth -= damage;
        Debug.Log($"Enemy took {damage} damage, current health: {_currentHealth}");
        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    public void AttackPlayer(int damage)
    {
        if (_playerConrtoller != null)
        {
            Player player = _playerConrtoller.GetComponent<Player>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }
        }
    }
    private void Die()
    {
        LevelManager levelManager = Object.FindFirstObjectByType<LevelManager>(FindObjectsInactive.Exclude);
        if (levelManager != null)
        {
            levelManager.RemoveEnemy(gameObject);
        }

        Destroy(gameObject);
    }
}