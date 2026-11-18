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

    public Tilemap FloorTileMap => _floorTileMap;



    [SerializeField] private WallCruck[] _wallCruck;
    bool IsCruck;
    private float _crackChance = 0.15f;

    public void GenerationRoom(int width, int height)
    {

        if (_floorTileMap != null && _floorTileMap.transform.parent != null)
        {
            Tilemap[] allTilemaps = _floorTileMap.transform.parent.GetComponentsInChildren<Tilemap>();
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
        SpawnObstacles(width, height);
        Physics2D.SyncTransforms();

        for (int x = 1; x < width - 1; x++)
        {

            for (int y = 1; y < height - 3; y++)
            {
                _floorTileMap.SetTile(new Vector3Int(x, y, 0), _floorTile);
            }

            IsCruck = Random.Range(0f, 1f) < _crackChance && _wallCruck.Length > 0; // Смотрим будет ли трещина или нет
            
            if (IsCruck)
            {
                int randomIndex = Random.Range(0, _wallCruck.Length);
                _capWallTile.SetTile(new Vector3Int(x, height - 1, 0), _wallCruck[randomIndex]._capTile);
                
                _wallTileMap.SetTile(new Vector3Int(x, height - 2, 0), _wallCruck[randomIndex]._upperTile);

                _wallTileMap.SetTile(new Vector3Int(x, height - 3, 0), _wallCruck[randomIndex]._lowerTile);
            }
            else
            {
                _capWallTile.SetTile(new Vector3Int(x, height - 1, 0), _capTile);

                if (_upperWallTile != null && _upperWallTile.Length > 0)
                {
                    int randomIndex = Random.Range(0, _upperWallTile.Length);
                    _wallTileMap.SetTile(new Vector3Int(x, height - 2, 0), _upperWallTile[randomIndex]);
                }

                if (_lowerWallTile != null && _lowerWallTile.Length > 0)
                {
                    int randomIndex = Random.Range(0, _lowerWallTile.Length);
                    _wallTileMap.SetTile(new Vector3Int(x, height - 3, 0), _lowerWallTile[randomIndex]);
                }
            }
        }
        for (int y = 0; y < height; y++)
        {
            _capWallTile.SetTile(new Vector3Int(0, y, 0), _capTile);             // Левая стена
            _capWallTile.SetTile(new Vector3Int(width - 1, y, 0), _capTile);     // Правая стена
        }

        for (int x = 0; x < width; x++)
        {
            _capWallTile.SetTile(new Vector3Int(x, 0, 0), _capTile);
        }
    }    

    private void SpawnObstacles(int width, int height)
    {
        



    }
}