using UnityEngine;

public class DoorTrigger : MonoBehaviour
{
    [SerializeField] private LevelManager _levelManager;

    private void Awake()
    {
        if (_levelManager == null)
        {
            _levelManager = FindFirstObjectByType<LevelManager>();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Переход запускается, только если в зону вошел Игрок
        if (other.CompareTag("Player"))
        {
            _levelManager.GenerateRoom();
        }
    }
}