using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private Generation _generation;
    //Параметры комнаты
    [SerializeField] private int _roomWidth = 30;
    [SerializeField] private int _roomHeight = 30;
    //Сам игрок, его позиция стартовая
    [SerializeField] private Transform _playerStart;
    [SerializeField] private Player _player;

    //Класс поиска пути, его параметры
    [SerializeField] private PathGrid _pathGrid;
    //Враги, их позиции стартовые(рандомные), их параметры
    [SerializeField] private Enemy[] _enemies;
    //Условие открытия двери, её позиция, её параметры


    private List<GameObject> _aliveEnemy = new List<GameObject>();
    int _enemyCount = 3;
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

        _generation.GenerationRoom(_roomWidth, _roomHeight);

        if(_player!= null && _playerStart != null)
        {
            _player.transform.position = _playerStart.position; // Перемещаем игрока в стартовую позицию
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
                Debug.Log($"Враг заспавнен на позиции {spawnPos}");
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
            Debug.Log("Door is now open!");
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
