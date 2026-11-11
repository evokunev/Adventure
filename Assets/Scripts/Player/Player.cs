using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    [SerializeField] private PlayerParam _playerParam;
    private Rigidbody2D _rb;
    private Animator _animator;
    public bool _isDead = false;
    


    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponentInChildren<Animator>();
    }
    void Start()
    {
        _playerParam.ResetHealth();
    }

    public void TakeDamage(int damage)
    {
        if (_isDead) return; 

        _playerParam.currentHealth -= damage;
        Debug.Log(_playerParam.currentHealth);
        if (_playerParam.currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        _isDead = true;
        if (_animator != null)
        {
            _animator.ResetTrigger("Attack");
            _animator.SetBool("Die", true);
        }
            Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        // 3. Отключаем физику движения персонажа
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        // 4. Отключаем скрипт управления игроком (чтобы нельзя было двигаться мертвым)
        PlayerConrtoller controller = GetComponent<PlayerConrtoller>();
        if (controller != null) controller.enabled = false;

        StartCoroutine(RestartLevelRoutine());
    }

    private IEnumerator RestartLevelRoutine()
    {
        yield return new WaitForSeconds(1.5f);

        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.name);
    }
}
