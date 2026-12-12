using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[System.Serializable]
public struct WallCruck
{
    public string name;
    public TileBase _capTile;
    public TileBase _upperTile;
    public TileBase _lowerTile;
}

public class Generation : MonoBehaviour
{
    // lava
    [SerializeField] private TileBase _lavaRight;
    [SerializeField] private TileBase _lavaLeft;
    [SerializeField] private TileBase _lavaBottom;
    [SerializeField] private TileBase _lavaCurveToTheRight;
    [SerializeField] private TileBase _lavaCurveToTheLeft;
    [SerializeField] private TileBase _lavaFill;
    [SerializeField] private Tilemap _lavaTileMap;


    [SerializeField] private TileBase _chasmTile;
    [SerializeField] private Tilemap _chasmTileMap; // пропасть
    [SerializeField] private GameObject[] BigObstacles; // фонтан и телепорт
    [SerializeField] private GameObject[] SmallObstacles; // Колонны и тд
    private int _minObstacleCountSmall = 3;
    private int _maxObstacleCountSmall = 6;


    [SerializeField] private Tilemap _wallTileMap;
    [SerializeField] private Tilemap _floorTileMap;

    [SerializeField] private Tilemap _capWallTile;
    [SerializeField] private TileBase[] _upperWallTile;
    [SerializeField] private TileBase[] _lowerWallTile;
    [SerializeField] private TileBase _floorTile;
    [SerializeField] private TileBase _capTile;

    // Мох
    [SerializeField] private Tilemap _mossTileMap;
    [SerializeField] private TileBase _mossTile;
    [SerializeField] private TileBase _polTileWall;

    public Tilemap FloorTileMap => _floorTileMap;


    [SerializeField] private WallCruck[] _wallCruck;
    bool IsCruck;
    private float _crackChance = 1.0f;

    public void GenerationRoom(int width, int height)
    {
        Tilemap[] allTilemaps = null;

        if (_floorTileMap != null && _floorTileMap.transform.parent != null)
        {
            allTilemaps = _floorTileMap.transform.parent.GetComponentsInChildren<Tilemap>();
            foreach (Tilemap tm in allTilemaps)
            {
                tm.ClearAllTiles();
            }
        }
        else
        {
            _floorTileMap.ClearAllTiles();
            _wallTileMap.ClearAllTiles();
            _capWallTile.ClearAllTiles();
        }
        

        IsCruck = UnityEngine.Random.Range(0f, 1f) < _crackChance; // Шанс того что на карте будет не спрлошной пол а с пропастями
        int maxCruckCount = Mathf.Min(width, height) / 5; // Максимальное количество пропастей на карте

        DrawArena(width, height);
  
        //GenerateChasmLayout(width, height);
        SpawnObstacles(width, height);

        if (_chasmTileMap != null)
        {
            var tilemapCol = _chasmTileMap.GetComponent<TilemapCollider2D>();
            if (tilemapCol != null) tilemapCol.ProcessTilemapChanges();

            var compositeCol = _chasmTileMap.GetComponent<CompositeCollider2D>();
            if (compositeCol != null) compositeCol.GenerateGeometry();
        }

        if (allTilemaps != null)
        {
            foreach (Tilemap tm in allTilemaps)
            {
                if (tm.TryGetComponent(out TilemapCollider2D tmCol))
                    tmCol.ProcessTilemapChanges();

                if (tm.TryGetComponent(out CompositeCollider2D compCol))
                    compCol.GenerateGeometry();
            }
        }

        Physics2D.SyncTransforms();
    }

    private void DrawArena(int width, int height)
    {
        int top = height - 4; // верхняя граница
       

        const int maxInset = 5;

        int leftLimit = maxInset;
        int rightLimit = width - 1 - maxInset;

        int left = UnityEngine.Random.Range(1, leftLimit + 1);
        int right = UnityEngine.Random.Range(rightLimit, width - 1);

        // 1. ставим пол по горизонтальym линиям
        for (int y = 1; y <= top; y++)
        {
            if (y > 1)
            {
                left = Mathf.Clamp(left + UnityEngine.Random.Range(-1, 2), 1, leftLimit); // это координаты первой и последней клетки пола в ряду.
                right = Mathf.Clamp(right + UnityEngine.Random.Range(-1, 2), rightLimit, width - 2);
            }

            for (int x = left; x <= right; x++)
            {
                var cell = new Vector3Int(x, y, 0);
                _floorTileMap.SetTile(cell, _floorTile);
            }
        }

        for (int y = 0; y <= height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var cell = new Vector3Int(x, y, 0);
                if (_floorTileMap.HasTile(cell) || _wallTileMap.HasTile(cell) || _capWallTile.HasTile(cell))
                    continue;

                bool floorLeft = _floorTileMap.HasTile(cell + Vector3Int.left);
                bool floorRight = _floorTileMap.HasTile(cell + Vector3Int.right);
                bool floorUp = _floorTileMap.HasTile(cell + Vector3Int.up);
                bool floorDown = _floorTileMap.HasTile(cell + Vector3Int.down);

                TileBase tile = _lavaFill;

                if (floorLeft)
                {
                    tile = _lavaRight;
                }
                else if (floorRight)
                {
                    tile = _lavaLeft;
                }
                else if (floorUp)
                {
                    tile = _lavaBottom;
                }
                else if (!floorDown)
                {
                    if (_floorTileMap.HasTile(cell + Vector3Int.up + Vector3Int.right) ||
                        _floorTileMap.HasTile(cell + Vector3Int.down + Vector3Int.right))
                    {
                        tile = _lavaCurveToTheLeft;
                    }
                    else if (_floorTileMap.HasTile(cell + Vector3Int.up + Vector3Int.left) ||
                             _floorTileMap.HasTile(cell + Vector3Int.down + Vector3Int.left))
                    {
                        tile = _lavaCurveToTheRight;
                    }
                }

                _lavaTileMap.SetTile(cell, tile);
            }
        }

        for (int x = 0; x < width - 1; x++)
        {
            var FloorCell = new Vector3Int(x, top, 0);
            if (!_floorTileMap.HasTile(FloorCell)) continue;

            int leftDoor = width / 3;
            int rightDoor = (width / 3) * 2;



            var Cap = new Vector3Int(x, top + 4, 0);
            _capWallTile.SetTile(Cap, _capTile);
            if (Math.Abs(x - leftDoor) <= 1 || Math.Abs(x - rightDoor) <= 1)
            {
                _wallTileMap.SetTile(new Vector3Int(x, top + 3, 0), _polTileWall);
                continue; 
            }
            var Lower = new Vector3Int(x, top + 1, 0);
            var Upper = new Vector3Int(x, top + 2, 0);
            var Upper2 = new Vector3Int(x, top + 3, 0);

            if (_lowerWallTile != null && _lowerWallTile.Length > 0)
            {
                int randomIndex = UnityEngine.Random.Range(0, _lowerWallTile.Length);
                _wallTileMap.SetTile(Lower, _lowerWallTile[randomIndex]);
            }

            if(_upperWallTile != null && _upperWallTile.Length > 0)
            {
                int randomIndex = UnityEngine.Random.Range(0, _upperWallTile.Length);
                _wallTileMap.SetTile(Upper, _upperWallTile[randomIndex]);
                _wallTileMap.SetTile(Upper2, _upperWallTile[randomIndex]);
            }

        }
        DrawMoss(width, height);
    }


    private void GenerateChasmLayout(int width, int height)
    {
        int playableWidth = width - 2; // Учитываем границы
        int playableHeight = height - 4; // Учитываем границы

        int layoutType = UnityEngine.Random.Range(0, 3); // 5 различных типов планировок

        switch (layoutType)
        {
            case 0:
                // Крест
                int cutX = UnityEngine.Random.Range(10, 15);
                int cutY = UnityEngine.Random.Range(5, 10);
                FloorCut(1,1,cutX,cutY);
                FloorCut(1, playableHeight - cutY, cutX, cutY);
                FloorCut(playableWidth - cutX, 1, cutX, cutY);
                FloorCut(playableWidth - cutX, playableHeight - cutY, cutX, cutY);
                break;

                
            case 1:
                // Г-образная форма
                if (UnityEngine.Random.value < 0.5f)
                {
                    // Вариант 1: Горизонтальная часть внизу, вертикальная часть слева
                    int cutX1 = UnityEngine.Random.Range(3, playableWidth / 2);
                    int cutY1 = UnityEngine.Random.Range(3, playableHeight / 2);
                    FloorCut(1, 1, cutX1, cutY1); // Горизонтальная часть
                    FloorCut(1, cutY1 + 1, cutX1, playableHeight - cutY1 - 2); // Вертикальная часть
                }
                else
                {
                    // Вариант 2: Горизонтальная часть вверху, вертикальная часть справа
                    int cutX2 = UnityEngine.Random.Range(playableWidth / 2, playableWidth - 3);
                    int cutY2 = UnityEngine.Random.Range(playableHeight / 2, playableHeight - 3);
                    FloorCut(cutX2 + 1, cutY2 + 1, playableWidth - cutX2 - 2, playableHeight - cutY2 - 2); // Горизонтальная часть
                    FloorCut(cutX2 + 1, 1, playableWidth - cutX2 - 2, cutY2); // Вертикальная часть
                }
                break;

            case 2:
                // Кольцо
                float radius = Mathf.Min(playableWidth, playableHeight) * 0.3f;

                FloorCircleCut(
                    (playableWidth - 1) / 2f,
                    (playableHeight - 1) / 2f,
                    radius
                );

                break;
                
        }
    }



    private void FloorCircleCut(float centerX, float centerY, float radius)
    {
        int minX = Mathf.Max(1, Mathf.FloorToInt(centerX - radius));
        int maxX = Mathf.Min(_floorTileMap.size.x - 2, Mathf.CeilToInt(centerX + radius));
        int minY = Mathf.Max(1, Mathf.FloorToInt(centerY - radius));
        int maxY = Mathf.Min(_floorTileMap.size.y - 4, Mathf.CeilToInt(centerY + radius));
        for (int x = minX; x <= maxX; x++)
        {
            for (int y = minY; y <= maxY; y++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), new Vector2(centerX, centerY));
                if (distance < radius)
                {
                    _floorTileMap.SetTile(new Vector3Int(x, y, 0), null); // Убираем плитку пола, создавая пропасть
                    _chasmTileMap.SetTile(new Vector3Int(x, y, 0), _chasmTile); // ставим плитку пропасти(заглушка)
                }
            }
        }
    }

    private void FloorCut(int StartX, int StartY, int width, int height)
    {
        for (int x = StartX; x < StartX + width; x++)
        {
            for (int y = StartY; y < StartY + height; y++)
            {
                _floorTileMap.SetTile(new Vector3Int(x, y, 0), null);
                _chasmTileMap.SetTile(new Vector3Int(x, y, 0), _chasmTile); // ставим плитку пропасти(заглушка)
            }
        }
    }

    private void DrawMoss(int width, int height) 
    {
        _mossTileMap.ClearAllTiles();

        var roomSeed = new System.Random(UnityEngine.Random.Range(0, 10000));
        int OffsetX = roomSeed.Next(0, 10000);
        int OffsetY = roomSeed.Next(0, 10000);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                var cell = new Vector3Int(x, y, 0);
                if (_floorTileMap.HasTile(cell))
                {
                    float noiseValue = Mathf.PerlinNoise((x + OffsetX) * 0.18f, (y + OffsetY) * 0.18f);
                    if (noiseValue > 0.65f)
                    {
                        _mossTileMap.SetTile(cell, _mossTile);
                    }
                }
            }
        }

    }
    private readonly List<GameObject> _spawnedObstacles = new List<GameObject>();
    private void SpawnObstacles(int width, int height)
    {
        _spawnedObstacles.Clear();

        List<Bounds> occupied = new List<Bounds>();
        PlaceObstacles(BigObstacles, 1, width, height, occupied);
        PlaceObstacles(SmallObstacles, UnityEngine.Random.Range(3, 6), width, height, occupied);
    }

    private void PlaceObstacles(GameObject[] Obstacles, int countObstacles, int width, int height, List<Bounds> occupied)
    {
        if (Obstacles == null || Obstacles.Length == 0) return;

        int Successfulattempts = 0;

        for (int attempt = 0; attempt < 30 && Successfulattempts < countObstacles; attempt++)
        {
            int x = UnityEngine.Random.Range(2, width-2);
            int y = UnityEngine.Random.Range(6, height-6);
            var cell = new Vector3Int(x,y,0);
            
            if (!_floorTileMap.HasTile(new Vector3Int(x, y, 0))) continue;

            int index = UnityEngine.Random.Range(0, Obstacles.Length);
            GameObject prefab = Obstacles[index];
            if (prefab == null) continue;

            Vector3 position = _floorTileMap.GetCellCenterWorld(cell);
            GameObject instance = Instantiate(prefab, position, Quaternion.identity); // Копия обьекта
            SpriteRenderer sprite = instance.GetComponent<SpriteRenderer>();

            if (sprite != null)
            {
                Bounds area = sprite.bounds;
                Collider2D collider = instance.GetComponent<Collider2D>();
                if (collider != null)
                {
                    Physics2D.SyncTransforms();
                    area.Encapsulate(collider.bounds);
                }
                if (FitsOnFloor(area, height) &&
                !occupied.Exists(other => other.Intersects(area)))
                {
                    occupied.Add(area);
                    _spawnedObstacles.Add(instance);
                    Successfulattempts++;
                    continue;
                }
            }

            instance.SetActive(false);
            Destroy(instance);
        }
    }

    private bool FitsOnFloor(Bounds area, int height)
    {
        Vector3Int min = _floorTileMap.WorldToCell(area.min);
        Vector3Int max = _floorTileMap.WorldToCell(area.max);

        if (min.y < 5 || max.y > height - 6) { return false; }

        for (int y = min.y; y < max.y; y++)
            for (int x = min.x; x < max.x; x++)
            {
                if (!_floorTileMap.HasTile(new Vector3Int(x, y, 0)))
                    return false;
            }
        return true;
    }
}
