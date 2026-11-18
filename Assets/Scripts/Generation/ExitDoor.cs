using System;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ExitDoor : MonoBehaviour
{
    [SerializeField] private TileBase _doorOpen;
    [SerializeField] private TileBase _doorClosed;
    [SerializeField] private Tilemap _tilemap;
    [SerializeField] private Vector3Int _door1Position; 
    [SerializeField] private Vector3Int _door2Position;
    [SerializeField] private LevelManager _levelManager;
    private BoxCollider2D _doorCollider;
    [SerializeField] private SpriteRenderer _doorSprite;
    // Отрисовка двери на сцене

    // При каком условии дверь открыта, а при каком закрыта
    // логика смены спрайта двери в зависимости от состояния (открыта/закрыта)
    // Логика перехода на новый уровень(при соприкосновении с дверью и выполнении условия открытия двери) 
    private void Awake()
    {
        _doorCollider = GetComponent<BoxCollider2D>();
    }
    void Update()
    {
        Door();
    }

    public void Door()
    {
        _tilemap.SetTile(_door1Position, _doorClosed);
        _tilemap.SetTile(_door2Position, _doorClosed);


        int X = _levelManager._roomWidth; // Получаем ширину комнаты из LevelManager
        int Y = _levelManager._roomHeight; // Получаем высоту комнаты из LevelManager

        _door1Position = new Vector3Int(X / 3, Y - 2, 0); // Позиция первой двери
        _door2Position = new Vector3Int((X / 3) * 2, Y - 2, 0); // Позиция второй двери

        int countEnemy = _levelManager._aliveEnemy.Count; // Получаем количество живых врагов из LevelManager

        if (countEnemy == 0)
        {
            _tilemap.SetTile(_door1Position, _doorOpen);
            _tilemap.SetTile(_door2Position, _doorOpen);
            _doorCollider.isTrigger = true; // Делаем коллайдер двери триггером, чтобы игрок мог пройти через него
            _doorCollider.size = _doorSprite.sprite.bounds.size;
            _doorCollider.offset = _doorSprite.sprite.bounds.center;
        }

    }
}
