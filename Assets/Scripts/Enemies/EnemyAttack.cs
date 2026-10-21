using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] private EnemyParam _enemyParam;
    [SerializeField] private Player player;
    private LayerMask _layerMask;
    private float _attackRange = 1.5f;
    private int _attackDamage;
    private Animator _animator;
    void Awake()
    {
        _enemyParam = GetComponent<EnemyParam>();
        _layerMask = LayerMask.GetMask("Player");
        _attackDamage = _enemyParam.Damage;
        _animator = GetComponent<Animator>();
    }

    void Update()
    {
        if(Vector2.Distance(transform.position, player.transform.position) <= _attackRange)
        {
            _animator.SetTrigger("Hit");
            Attack();
        }
    }

    public void Attack()
    {
        player.TakeDamage(_attackDamage);
    }
}
