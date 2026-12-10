using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using Unity.Cinemachine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private Generation _generation;
    [SerializeField] private GameObject _hubLocation;
    //Параметры комнаты
    public int _roomWidth;
    public int _roomHeight;
    //Сам игрок, его позиция стартовая
    [SerializeField] private Transform _playerStart;
    [SerializeField] private Player _player;

    // Camera
    [SerializeField] private BoxCollider2D _arenaCameraBounds;
    [SerializeField] private CinemachineConfiner2D _arenaConfiner;

    //Класс поиска пути, его параметры
    [SerializeField] private PathGrid _pathGrid;
    //Враги, их позиции стартовые(рандомные), их параметры
    [SerializeField] private Enemy[] _enemies;
    //Условие открытия двери, её позиция, её параметры
    [SerializeField] private DoorTrigger _doorTrigger;


    public List<GameObject> _aliveEnemy = new List<GameObject>();
    public int _enemyCount = 3;
    private int _indexRoom;
    private Collider2D _doorCollider;

    private void Start()
    {

        GameObject DoorObject = GameObject.FindWithTag("Door");
        if (DoorObject != null)
        {
            _doorCollider = DoorObject.GetComponent<Collider2D>();
        }
        //GenerateRoom();
    }

    public void GenerateRoom()
    {
        _doorCollider.enabled = false; // Блокируем дверь при генерации новой комнаты
        _indexRoom++; // Считаем номер комнаты
        Debug.Log($"Генерация комнаты №{_indexRoom}");

        ClearEnemies(); // Удаляем всех врагов из предыдущей комнаты

        _roomWidth = Random.Range(34, 41);
        _roomHeight = Random.Range(20, 25);

        if (_hubLocation != null) _hubLocation.SetActive(false); // Деактивируем локацию хаба при генерации комнаты

        _generation.GenerationRoom(_roomWidth, _roomHeight);

        // Camera
        var tilemap = _generation.FloorTileMap;
        var boundsTransform = _arenaCameraBounds.transform;

        Vector2 min = boundsTransform.InverseTransformPoint(
            tilemap.CellToWorld(Vector3Int.zero));

        Vector2 max = boundsTransform.InverseTransformPoint(
            tilemap.CellToWorld(new Vector3Int(_roomWidth, _roomHeight+1, 0)));

        _arenaCameraBounds.size = max - min;
        _arenaCameraBounds.offset = (min + max) * 0.5f;

        _arenaConfiner.enabled = true;
        _arenaConfiner.InvalidateBoundingShapeCache();
        if (_doorTrigger != null)
        {
            _doorTrigger.SpawnClosedDoors(_roomWidth, _roomHeight);
        }

        if (_player != null)
        {
            var spawnCell = new Vector3Int(_roomWidth / 2, 3, 0);
            _player.transform.position =
                _generation.FloorTileMap.GetCellCenterWorld(spawnCell);
        }

        if (_pathGrid != null)
        {
            _pathGrid.groundTilemap = _generation.FloorTileMap;
            _pathGrid.CreateGrid(); // Создаем сетку для поиска пути
        }

        SpawnEnemyes(); // Спавним врагов в комнате

    }
    public void SpawnEnemyes()
    {
        if (_enemies == null || _enemies.Length == 0 || _pathGrid == null)
        {
            Debug.LogWarning("Не назначен массив врагов или PathGrid в LevelManager!");
            return;
        }
        int spawned = 0;
        int attempts = 0;
        int maxAttempts = 50;
        while (_aliveEnemy.Count < _enemyCount && attempts < maxAttempts)
        {
            attempts++;
            int spawnX = Random.Range(3, _roomWidth - 1);
            int spawnY = Random.Range(3, _roomHeight - 4);
            Vector3 spawnPos = new Vector3(spawnX + 0.5f, spawnY + 0.5f, 0);
            Node node = _pathGrid.GetNodeFromWorld(spawnPos);
            if (node != null && node.IsWalkable)
            {
                Enemy randomPrefabEnemy = _enemies[Random.Range(0, _enemies.Length)];
                GameObject enemyInstance = Instantiate(randomPrefabEnemy.gameObject, spawnPos, Quaternion.identity);
                _aliveEnemy.Add(enemyInstance);
                spawned++;
            }
        }
    }

    public void RemoveEnemy(GameObject enemy) // Выполняется в Enemy.cs при смерти врага    
    {
        if(_aliveEnemy.Contains(enemy))
        {
            _aliveEnemy.Remove(enemy);
        }
        if(_aliveEnemy.Count == 0)
        {
            _doorCollider.enabled = true; // Разблокируем дверь, когда все враги убиты
            _doorTrigger.OpenDoors(); // Открываем дверь
        }
    }


    public void ClearEnemies()
    {
        foreach (var enemy in _aliveEnemy)
        {
            Destroy(enemy);
        }
        _aliveEnemy.Clear();
    }
}
