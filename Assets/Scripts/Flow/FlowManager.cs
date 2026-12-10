using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

//TODO : Update le BFS à CHAQUE changement de la map via des events !
public class FlowManager : MonoBehaviour
{
    [SerializeField] private TilesManager tilesManager;
    [SerializeField] private MapGenerator mapGenerator;
    [SerializeField] private Tilemap gridTilemap;
    private List<Vector3Int> targets = new List<Vector3Int>();
    private Dictionary<Vector3Int, int> distanceMapMelee = new Dictionary<Vector3Int, int>();
    private Dictionary<Vector3Int, int> distanceMapFlying = new Dictionary<Vector3Int, int>();
    private Dictionary<Vector3Int, int> distanceMapRanged = new Dictionary<Vector3Int, int>();
    private Vector3Int[] directions = {
        Vector3Int.up, Vector3Int.right, Vector3Int.down, Vector3Int.left,
        new Vector3Int(1, 1, 0), new Vector3Int(1, -1, 0), new Vector3Int(-1, -1, 0), new Vector3Int(-1, 1, 0)};
    private int newDist;
    private int currentDist;
    private int stepCost;
    private int bestIndex;
    //public TileBase targetTile;
    //public TileBase wallTile;
    //I'm tired boss
    public int rangedTileRange = 1;

    //Events subscriptions
    void OnEnable()
    {
        MapGenerator.OnBasePlaced += AddTarget;
        MapGenerator.OnUpdateMapFlow += CalculateAllFlows;
        MapManager.OnUpdateTowerFlow += CalculateAllFlows;
    }
    void OnDisable()
    {
        MapGenerator.OnBasePlaced -= AddTarget;
        MapGenerator.OnUpdateMapFlow -= CalculateAllFlows;
        MapManager.OnUpdateTowerFlow -= CalculateAllFlows;
    }


    void Start()
    {
        //Au cas ou ???
        newDist = 1;
        currentDist = 1;
        stepCost = 1;
        bestIndex = 0;
        //AddTarget(Vector3Int.RoundToInt(tilesManager.getPositionBase()));
        //Debug.Log(tilesManager.getPositionBase());
        CalculateAllFlows();

    }

    void Update()
    {
        //CalculateAllFlows();
    }
    /*
     Sera utile pour update à chaque nouvelles cibles placées
    /// <summary>
    /// Place a target into the map
    /// Public to be called from InputManager [Deprecated ?]
    /// </summary>
    /// <param name="worldPos"></param>
    public void AddTarget(Vector3 worldPos)
    {
        Vector3Int cellPos = gridTilemap.WorldToCell(worldPos);
        if (!targets.Contains(cellPos) && !obstacles.Contains(cellPos))
        {
            targets.Add(cellPos);
            gridTilemap.SetTile(cellPos, targetTile);
            CalculateAllFlows();
        }
    }

    /// <summary>
    /// Place a wall in the map
    /// Public to be called from InputManager [Deprecated ?]
    /// </summary>
    /// <param name="worldPos"></param>
    public void AddWall(Vector3 worldPos)
    {
        Vector3Int cellPos = gridTilemap.WorldToCell(worldPos);
        if (!obstacles.Contains(cellPos) && !targets.Contains(cellPos))
        {
            obstacles.Add(cellPos);
            gridTilemap.SetTile(cellPos, wallTile);
            CalculateAllFlows();
        }
    }
    */

    public void AddTarget(Vector3Int cellPos)
    {
        targets.Add(cellPos);
        CalculateAllFlows();
    }

    /// <summary>
    /// Rapid function to allow to see more clearly how my runBFS proceed
    /// </summary>
    void CalculateAllFlows()
    {
        //Melee
        RunBFS(EnemyType.Melee, distanceMapMelee);
        //Flying
        RunBFS(EnemyType.Flying, distanceMapFlying);
        //Ranged
        RunBFS(EnemyType.Ranged, distanceMapRanged);
    }

    /// <summary>
    /// See if a cell is crossable
    /// </summary>
    /// <param name="cell"></param>
    /// <param name="isFlying"></param>
    /// <returns></returns>
    private bool CanTraverseCell(Vector3Int cell, bool isFlying)
    {
        return isFlying ? tilesManager.CanFlyAbove(cell) : tilesManager.CanWalkOn(cell);
    }

    private bool CanStepDiagonally(Vector3Int origin, Vector3Int dir, bool isFlying)
    {
        if (dir.x == 0 || dir.y == 0) return true;

        Vector3Int sideX = origin + new Vector3Int(dir.x, 0, 0);
        Vector3Int sideY = origin + new Vector3Int(0, dir.y, 0);

        return CanTraverseCell(sideX, isFlying) && CanTraverseCell(sideY, isFlying);
    }

    //Virtuellement marche, mais commence avec 0 targets lol donc fait rien
    /// <summary>
    /// Allow to create a pathfinding for each archetype of troups
    /// </summary>
    /// <param name="type"></param>
    /// <param name="map"></param>
    void RunBFS(EnemyType type, Dictionary<Vector3Int, int> map)
    {
        //Clear the dictionnary
        map.Clear();
        //Create a dynamic List of frontier tiles for a Multi-BFS
        List<Vector3Int> queue = new List<Vector3Int>();
        //Allow to know the type of troup -> what should be ignored
        bool isFlying = (type == EnemyType.Flying);
        //If range: allow range attack. Else no range attack 
        int radius = (type == EnemyType.Ranged) ? rangedTileRange - 1 : 0;
        //For each frontier tiles in the targets
        foreach (var target in targets)
        {
            //Gérer le ranged case
            for (int dx = -radius; dx <= radius; dx++)
                for (int dy = -radius; dy <= radius; dy++)
                {
                    //New vector around target tile
                    Vector3Int t = target + new Vector3Int(dx, dy, 0);
                    //If flying : Ignore
                    //TODO : change for Jason DONE. Hope nothing breaks
                    if (!CanTraverseCell(t, isFlying)) continue;
                    //If in map->is target-> add to the queue and set starting distance to 0
                    if (!map.ContainsKey(t)) { queue.Add(t); map[t] = 0; }
                }
        }
        //Updates gridTilemap.cellBounds so empty outer cells aren't unnecessarily included in the active grid bounds.
        gridTilemap.CompressBounds();
        //Get the bounds of the tilemap to avoid checking outside of it
        BoundsInt bounds = gridTilemap.cellBounds;
        //Cpabien Djikstra multi source
        while (queue.Count > 0)
        {
            bestIndex = 0;
            //Clever. On prend le point avec le poids ? minimal et on regarde ses voisins.
            for (int i = 1; i < queue.Count; i++)
            {
                if (map[queue[i]] < map[queue[bestIndex]])
                {
                    bestIndex = i;
                }
            }
            //Set the current point to the best point in the queue
            Vector3Int current = queue[bestIndex];
            //Remove the current point from the queue
            queue.RemoveAt(bestIndex);
            //Get the current distance from the map
            currentDist = map[current];
            //Check neighbors in all 8 directions
            foreach (var dir in directions)
            {
                //Same as before, check around tile
                Vector3Int neighbor = current + dir;
                //Set the step cost to 14 for diagonal moves and 10 for straight moves
                //Could serve more in the future for different types of terrain
                stepCost = (dir.x != 0 && dir.y != 0) ? 14 : 10;
                //Check if the neighbor is within bounds
                //If not, skip to the next neighbor
                if (!bounds.Contains(neighbor)) continue;
                //Check if the neighbor is traversable based on the type of enemy
                if (!CanTraverseCell(neighbor, isFlying)) continue;
                //Check if the neighbor can be stepped on diagonally
                if (!CanStepDiagonally(current, dir, isFlying)) continue;
                //Calculate the new distance to the neighbor
                newDist = currentDist + stepCost;
                //If distance to neighbor better than previous distance :
                //Update the distance to the neighbor
                //Add the neighbor to the queue if not already in it
                if (!map.ContainsKey(neighbor) || newDist < map[neighbor])
                {
                    map[neighbor] = newDist;
                    if (!queue.Contains(neighbor))
                    {
                        queue.Add(neighbor); //COME HERE !! crochet de Chopper
                    }
                }
            }
        }
    }

    /// <summary>
    /// Allow to place the vector on the tile depending on the troup
    /// </summary>
    /// <param name="worldPos"></param>
    /// <param name="type"></param>
    /// <returns></returns>
    public Vector3 GetMoveDirection(Vector3 worldPos, EnemyType type)
    {
        //Get the cell position of the world position
        Vector3Int cellPos = gridTilemap.WorldToCell(worldPos);
        //Debug.Log("Cell Position: " + cellPos);
        //Work of art
        Dictionary<Vector3Int, int> activeMap =
            (type == EnemyType.Flying) ? distanceMapFlying :
            (type == EnemyType.Ranged) ? distanceMapRanged : distanceMapMelee;
        //Debug.Log("Avant activeMap.ContainsKey(cellPos)");
        //Debug.Log("Distance Map Flying: " + distanceMapFlying.Count);
        if (!activeMap.ContainsKey(cellPos)) { return Vector3.zero; }
        //Debug.Log("Une cellpos de flying " + activeMap.Keys.ToList()[32]);
        //Debug.Log("Après activeMap.ContainsKey(cellPos)");

        //Deprecated you bozo !!!
        //le 1 est par rapport au prix, on peut changer (SerializeField !!) Actuellement inutile en sah
        //EN VRAI, mieux que le système d'avant, risque de garder pour le moment
        //M'en rappelle plus... Y'a 2 conditions concurrente sur l'arret du ranged
        if (type == EnemyType.Ranged && activeMap[cellPos] <= 1)
        { return Vector3.zero; }

        bool isFlying = (type == EnemyType.Flying);
        currentDist = activeMap[cellPos];
        Vector3Int bestNeighbor = cellPos;

        foreach (var dir in directions)
        {
            Vector3Int neighbor = cellPos + dir;
            if (!activeMap.ContainsKey(neighbor)) continue;
            if (!CanStepDiagonally(cellPos, dir, isFlying)) continue;
            if (activeMap[neighbor] < currentDist)
            {
                currentDist = activeMap[neighbor];
                bestNeighbor = neighbor;
            }
        }
        if (bestNeighbor == cellPos) { return Vector3.zero; }
        Vector3 from = gridTilemap.GetCellCenterWorld(cellPos);
        Vector3 to = gridTilemap.GetCellCenterWorld(bestNeighbor);
        Vector3 moveDir = to - from;
        moveDir.y = 0f;
        //Debug.Log($"cell {cellPos} dist {activeMap[cellPos]} -> {bestNeighbor} dist {activeMap[bestNeighbor]}");
        return moveDir.normalized;
    }

    public bool IsTowerLegal()
    {
        //Convert 2D position to 3D position

        //Convert 2D to 3D position
        List<Vector3Int> enemySpawnsList = new List<Vector3Int>();
        //Convert 2D to 3D position
        foreach (var enemySpawn in mapGenerator.GetEnemySpawns())
        {
            enemySpawnsList.Add(new Vector3Int(enemySpawn.x, enemySpawn.y, 0));
        }
        foreach(var enemySpawn in enemySpawnsList)
        {
            if (!IsTowerLegalLing(enemySpawn))
            {
                //Debug.Log("Placement de tour illégal, un spawn d'ennemi ne peut pas atteindre une cible.");
                return false;
            }
        }
        //Debug.Log("HAPPY, Toutes les targets sont reachable !!!");
        return true;
    }
    private bool IsTowerLegalLing(Vector3Int enemySpawn)
    {

        //Run multi BFS

        Dictionary<Vector3Int, int> map = new Dictionary<Vector3Int, int>();
        map.Clear();
        List<Vector3Int> queue = new List<Vector3Int>();
        queue.Add(enemySpawn);
        map[enemySpawn] = 0;
        gridTilemap.CompressBounds();
        BoundsInt bounds = gridTilemap.cellBounds;
        //Cpabien Djikstra multi source
        while (queue.Count > 0)
        {
            bestIndex = 0;
            for (int i = 1; i < queue.Count; i++)
            {
                if (map[queue[i]] < map[queue[bestIndex]])
                {
                    bestIndex = i;
                }
            }
            Vector3Int current = queue[bestIndex];
            queue.RemoveAt(bestIndex);
            currentDist = map[current];
            //Check neighbors in all 8 directions
            foreach (var dir in directions)
            {
                Vector3Int neighbor = current + dir;
                stepCost = (dir.x != 0 && dir.y != 0) ? 14 : 10;
                if (!bounds.Contains(neighbor)) continue;
                if (!CanTraverseCell(neighbor, false)) continue;
                if (!CanStepDiagonally(current, dir, false)) continue;
                newDist = currentDist + stepCost;
                if (!map.ContainsKey(neighbor) || newDist < map[neighbor])
                {
                    map[neighbor] = newDist;
                    if (!queue.Contains(neighbor))
                    {
                        queue.Add(neighbor); //COME HERE !! crochet de Chopper
                    }
                }
            }
        }

        //Check if all enemy spawns can reach a target

        /*
        //check all map keys
        foreach (var key in map.Keys)
        {
            Debug.Log("Key " + key + " has distance " + map[key]);
        }
        //End Check
        */

        foreach (var target in targets)
        {
            if (!map.ContainsKey(target))
            {
                return false; // A target is unreachable
            }
        }
        return true; // All targets are reachable
    }
}