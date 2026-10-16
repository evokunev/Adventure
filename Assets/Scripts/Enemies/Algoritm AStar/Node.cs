using UnityEngine;

public class Node
{
    public bool IsWalkable;
    public Vector2Int gridpos;
    public Vector3 worldpos;
    public Node parent; // Откуда пришли на этот узел
    public int gCost; // Стоимость пути от начального узла до текущего узла
    public int hCost; // Стоимость пути от текущего узла до конечного узла
    public int fCost; // Общая стоимость пути (fCost = gCost + hCost)
    public Node(Vector2Int gridpos, Vector3 worldpos, bool IsWalkable)
    {
        this.gridpos = gridpos;
        this.worldpos = worldpos;
        this.IsWalkable = IsWalkable;
    }
}
