using System.Collections.Generic;
using UnityEngine;

public class Pathander : MonoBehaviour
{
    private PathGrid grid;
    
    public Transform startPoint;  // Сюда перетащим Врага
    public Transform targetPoint; // Сюда перетащим Игрока

    
    private void Awake()
    {
        grid = GetComponent<PathGrid>();
    }
    private void Update()
    {
        if (startPoint != null && targetPoint != null)
        {
            FindPath(startPoint.position, targetPoint.position);
        }
    }

    public List<Node> FindPath(Vector3 startworldpos, Vector3 targetworldpos)
    {
        // fCost = gCost + hCost
        // gCost = Расстояние от начальной точки (Его считать от начальной не надо, а от текущей точки получаем значение gCost и +1 так как клетка расположена вплотную)
        // hCost = Расстояние до конечной точки (Считаем по формуле Манхэттена)
        // 1. Создать два списка: открытый и закрытый.
        grid.ResetNodes();
        List<Node> openList = new List<Node>();
        List<Node> closedList = new List<Node>();

        Node startNode = grid.GetNodeFromWorld(startworldpos);
        Node targetNode = grid.GetNodeFromWorld(targetworldpos);

        Debug.Log($"Start: {startNode?.IsWalkable}, Target: {targetNode?.IsWalkable}");

        if (startNode == null || targetNode == null) return null;

        startNode.gCost = 0;
        startNode.hCost = ManhattanEvristic(startNode, targetNode);
        startNode.fCost = startNode.gCost + startNode.hCost;
        startNode.parent = null;

        // 2. Добавляем начальный узел в открытый список.
        openList.Add(startNode);
        // 3. Начинаем цикл(While) до тех пор, пока открытый список не пуст.
        while(openList.Count > 0)
        {
            Node currentNode = openList[0];
            for (int i = 1; i < openList.Count; i++)
            {
                if (openList[i].fCost < currentNode.fCost || openList[i].fCost == currentNode.fCost && openList[i].hCost < currentNode.hCost)
                {
                    currentNode = openList[i];
                }
            }
            if (currentNode == targetNode)
            {
                return ResearchPath(startNode, targetNode);
            }

            openList.Remove(currentNode);
            closedList.Add(currentNode);
            foreach (Node neighbor in grid.GetNeighbours(currentNode))
            {
                if (neighbor == null) continue;
                if (!neighbor.IsWalkable || closedList.Contains(neighbor)) continue;
                if (openList.Contains(neighbor))
                {
                    if (currentNode.gCost + 1 < neighbor.gCost)
                    {
                        neighbor.parent = currentNode;
                    }
                }
                else if (!openList.Contains(neighbor))
                {
                    openList.Add(neighbor);
                    neighbor.parent = currentNode;
                    neighbor.gCost = currentNode.gCost + 1;
                    neighbor.hCost = ManhattanEvristic(neighbor, targetNode);
                    neighbor.fCost = neighbor.gCost + neighbor.hCost;
                }
                if (currentNode == targetNode)
                {
                    return ResearchPath(startNode, targetNode);
                }
            }


        }
        // 4. Внутри цикла выбираем узел из открытого списка, считаем его стоимость и добавляем его в закрытый список.(После выполняем шаг 8, чтобы лишний раз не проверять узел)
        // 5. Проверяем его соседей. Если соседний узел не проходимый или уже в закрытом списке, пропускаем его, если нет то добавляем его в открытый список.
        // 6. Если соседний узел уже в открытом списке, проверяем его стоимость и если она меньше, чем у текущего узла, то обновляем его родителя на текущий узел.(Правильно ли я понял что если мы нашли в открытом списке у соседа меньшую стоимость, то обновляем текующу. как родителя и передим в тот узел?)
        // 7. Если соседний узел не в открытом списке, то добавляем его туда и устанавливаем его родителя на текущий узел.
        // (5-7) В цикле foreach (пункты 5–7) мы стоим на месте в currentNode и просто осматриваем всех 4 соседей вокруг себя, записывая им цены и родителей
        // 8. Если мы достигли целевого узла, то строим путь от целевого узла к началу, используя родительские ссылки.
        // 9. Если открытый список пуст, а путь не найден то возвращаем null.
        // 10. Возвращаем найденный путь.
        return null;
    }

    private List<Node> ResearchPath(Node start, Node end)
    {
        List<Node> path = new List<Node>();
        Node currentNode = end;
        while (currentNode != null)
        {
            if (currentNode == start) break;
            path.Add(currentNode);
            currentNode = currentNode.parent;
        }
        path.Reverse();
        grid.pathgrid = path;
        return path;
    }


    private int ManhattanEvristic(Node a, Node b)
    {
        return Mathf.Abs(a.gridpos.x - b.gridpos.x) + Mathf.Abs(a.gridpos.y - b.gridpos.y);
    }
}
