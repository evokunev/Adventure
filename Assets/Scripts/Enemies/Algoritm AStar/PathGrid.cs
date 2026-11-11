using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PathGrid : MonoBehaviour
{
    public Tilemap groundTilemap; // Ссылка на Tilemap, содержащую тайлы земли
    public LayerMask layerMask; // Слой, на котором находятся препятствия
    public float checkRadius = 0.1f; // Радиус проверки на наличие препятствий

    private Node[,] grid;
    private BoundsInt bounds;

    public List<Node> pathgrid;
    public bool isWalkable;

    private void Awake()
    {
        CreateGrid();
    }

    public void CreateGrid()
    {
        groundTilemap.CompressBounds(); // Сжимаем границы тайлмапа, чтобы получить точные размеры
        bounds = groundTilemap.cellBounds; // Получаем границы тайлмапа

        grid = new Node[bounds.size.x, bounds.size.y]; // Создаем сетку узлов строго под наш тайлмап

        for (int x = 0; x < bounds.size.x; x++)
        {
            for (int y = 0; y < bounds.size.y; y++)
            {
                Vector3Int cellPosition = new Vector3Int(bounds.xMin + x, bounds.yMin + y, 0);
                Vector3 worldPosition = groundTilemap.CellToWorld(cellPosition) + groundTilemap.tileAnchor;

                bool hasTile = groundTilemap.HasTile(cellPosition); // Проверяем, есть ли тайл в данной клетке
                bool hasObstacle = Physics2D.OverlapCircle(worldPosition, checkRadius, layerMask) != null; // Проверяем наличие препятствия в данной клетке

                bool isWalkable = hasTile && !hasObstacle; // Узел проходимый, если есть тайл и нет препятствия

                grid[x, y] = new Node(new Vector2Int(x, y), worldPosition, isWalkable);
            }
        }
    }
    public Node GetNodeFromWorld(Vector3 worldPosition)
    {
        Vector3Int cellPosition = groundTilemap.WorldToCell(worldPosition); // Преобразуем мировые координаты в координаты клетки тайлмапа
        int x = cellPosition.x - bounds.xMin; // Преобразуем координаты клетки в индексы массива (так как у нас карта может начинаться с отрицательных координат)
        int y = cellPosition.y - bounds.yMin;
        if (x >= 0 && x < bounds.size.x && y >= 0 && y < bounds.size.y)
        {
            return grid[x, y];
        }
        return null; // Возвращаем null, если позиция вне границ сетки
    }
    public void ResetNodes() 
    {
        for (int x = 0; x < bounds.size.x; x++)
        {
            for (int y = 0; y < bounds.size.y; y++)
            {
                var n = grid[x, y]; n.parent = null; n.gCost = int.MaxValue; n.hCost = 0; n.fCost = int.MaxValue;
            }
        }
    }
    public List<Node> GetNeighbours(Node node)
    {
        // 1. Получаем соседние узлы для каждого узла в сетке
        List<Node> neighborsList = new List<Node>();
        Vector2Int[] neighbors = {Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right};
        foreach (var direction in neighbors)
        {
            if (node.gridpos.x + direction.x >= 0 && node.gridpos.x + direction.x < bounds.size.x &&
                node.gridpos.y + direction.y >= 0 && node.gridpos.y + direction.y < bounds.size.y)
            {
                neighborsList.Add(grid[node.gridpos.x + direction.x, node.gridpos.y + direction.y]);
            }
       
        }
        return neighborsList;
        // 2. Проходимся по всем узлам в сетке и для каждого узла проверяем его соседей (вверх, вниз, влево, вправо)

        // 3. Если соседний узел находится в пределах сетки и является проходимым, добавляем его в список соседей иначе в список соседей добавляем null
        // 4. Возвращаем список соседей для каждого узла
        // 5. Важно учитывать, что соседние узлы могут быть как проходимыми, так и непроходимыми, поэтому нужно проверять их проходимость перед добавлением в список соседей
        // 6. Пункты с 2 по 5 не нужно реализовавывать здесь так как данная функция только для того чтобы найти соседей а не фильтровать.
    }

    private void OnDrawGizmos()
    {
        if (grid == null) return;

        foreach (Node n in grid)
        {
            // Белый — можно ходить, Красный — стена/вода
            Gizmos.color = n.IsWalkable ? new Color(1, 1, 1, 0.2f) : new Color(1, 0, 0, 0.4f);

            // Если клетка входит в найденный путь — красим в синий
            if (pathgrid != null && pathgrid.Contains(n))
            {
                Gizmos.color = Color.cyan;
            }

            Gizmos.DrawCube(n.worldpos, Vector3.one * 0.8f);
        }
    }
}
