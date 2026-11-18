using UnityEngine;

public class HubExitTrigger : MonoBehaviour
{
    [SerializeField] private LevelManager _levelManager;
    private bool _isTriggered = false;

    private void Awake()
    {
        if (_levelManager == null)
        {
            _levelManager = FindFirstObjectByType<LevelManager>();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_isTriggered) return;

        if (other.CompareTag("Player"))
        {
            _isTriggered = true;
            _levelManager.GenerateRoom();
        }
    }
}