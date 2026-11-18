using UnityEngine;
using UnityEngine.Tilemaps;

public class DoorTrigger : MonoBehaviour
{
    [SerializeField] private LevelManager _levelManager;
    [SerializeField] private Tilemap _tilemap;
    [SerializeField] private TileBase _doorOpen;
    [SerializeField] private TileBase _doorClosed;

    private Vector3Int _door1Position;
    private Vector3Int _door2Position;

    private BoxCollider2D _door1Collider;
    private BoxCollider2D _door2Collider;
    private bool _isOpen = false;

    private void Awake()
    {
        if (_levelManager == null)
        {
            _levelManager = FindFirstObjectByType<LevelManager>();
        }

        BoxCollider2D[] colliders = GetComponents<BoxCollider2D>();
        _door1Collider = colliders.Length > 0 ? colliders[0] : gameObject.AddComponent<BoxCollider2D>();
        _door2Collider = colliders.Length > 1 ? colliders[1] : gameObject.AddComponent<BoxCollider2D>();

        _door1Collider.isTrigger = true;
        _door2Collider.isTrigger = true;

        _door1Collider.enabled = false;
        _door2Collider.enabled = false;
    }

    public void SpawnClosedDoors(int roomWidth, int roomHeight)
    {
        _isOpen = false;

        // Сначала считаем координаты, и только потом ставим тайлы
        _door1Position = new Vector3Int(roomWidth / 3, roomHeight - 2, 0);
        _door2Position = new Vector3Int((roomWidth / 3) * 2, roomHeight - 2, 0);

        _tilemap.SetTile(_door1Position, _doorClosed);
        _tilemap.SetTile(_door2Position, _doorClosed);

        // Ставим объект в (0,0,0), чтобы offset коллайдеров совпадал с мировыми координатами тайлов
        transform.position = Vector3.zero;

        // Смещаем триггеры чуть ниже стены (Y - 1.2f), чтобы игрок касался порога с пола
        Vector3 worldPos1 = _tilemap.GetCellCenterWorld(_door1Position);
        Vector3 worldPos2 = _tilemap.GetCellCenterWorld(_door2Position);

        _door1Collider.size = new Vector2(1f, 1.5f);
        _door1Collider.offset = new Vector2(worldPos1.x, worldPos1.y - 1.2f);

        _door2Collider.size = new Vector2(1f, 1.5f);
        _door2Collider.offset = new Vector2(worldPos2.x, worldPos2.y - 1.2f);

        _door1Collider.enabled = false;
        _door2Collider.enabled = false;
    }

    // Вызывается 1 раз из LevelManager.RemoveEnemy(), когда врагов осталось 0
    public void OpenDoors()
    {
        _isOpen = true;

        _tilemap.SetTile(_door1Position, _doorOpen);
        _tilemap.SetTile(_door2Position, _doorOpen);

        _door1Collider.enabled = true;
        _door2Collider.enabled = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!_isOpen) return;

        if (other.CompareTag("Player"))
        {
            _isOpen = false; // Защита от двойного срабатывания
            _levelManager.GenerateRoom();
        }
    }
}