using UnityEngine;

public class AttackingState: EnemyState
{
    private Animator _animator;
    private float _attackCooldown = 1f;
    private float _attackDuration = 0.3f;
    private float _lastAttackTime;
    private int _attackDamage;
    public AttackingState(Enemy enemy, StateMachine stateMachine) : base(enemy, stateMachine) { }


    public override void Enter()
    {
        _enemy._rb.linearVelocity = Vector2.zero;
        _animator = _enemy._animator;
        _lastAttackTime = Time.time - _attackCooldown;
        _attackDamage = _enemy._enemyParam.Damage;

        Attack(_attackDamage);
    }
    public override void Update()
    {
        _enemy._rb.linearVelocity = Vector2.zero;
        bool isAnimationPlaying = Time.time < _lastAttackTime + _attackDuration;
        if (!isAnimationPlaying && !_enemy.IsPlayerInAttackRange())
        {
            _stateMachine.ChangeState(_enemy.chasingState);
            return;
        }
        if (Time.time >= _lastAttackTime + _attackCooldown)
        {
            Attack(_attackDamage);
        }
    }
    
    private void Attack(int _attackDamage)
    {
        _lastAttackTime = Time.time;
        _animator.SetTrigger("Hit");
        _enemy.AttackPlayer(_attackDamage);
    }

    public override void FixedUpdate() 
    {
        _enemy._rb.linearVelocity = Vector2.zero;
    }
    public override void Exit() 
    {
        _animator.ResetTrigger("Hit");
    }
}

