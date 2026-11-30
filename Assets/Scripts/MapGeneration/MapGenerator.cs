using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnityEditor.PlayerSettings;


public class MapGenerator : MonoBehaviour
{
    [SerializeField] private TilesManager tilesManager;

    enum GenType {PERLIN, WORMS, VORONOI, BSP};

    [SerializeField] private GenType genType;

    [Range(10, 1000)]
    [SerializeField] private int width = 100;

    [Range(10, 1000)]
    [SerializeField] private int height = 100;

    [Range(0f, 1f)]
    [SerializeField] private float perlinTreshold = 0.5f;

    [Range(1f, 200f)]
    [SerializeField] private float scale = 10f;

    [Range(1, 20)]
    [SerializeField] private int wormWidth = 1;

    [Range(1f, 100f)]
    [SerializeField] private float wormDistTreshold = 20f;

    [Range(1, 100)]
    [SerializeField] private int nbWorms = 5;

    [Range(1, 500)]
    [SerializeField] private int wormLength = 10;

    [Range(1f, 100f)]
    [SerializeField] private float voronoiScale = 10f;

    [Range(0f, 1f)]
    [SerializeField] private float voronoiTreshold = 0.5f;

    [Range(1, 100)]
    [SerializeField] private int BSPMaxIteration = 20;

    [Range(1, 50)]
    [SerializeField] private int BSPWallThickness = 5;

    [Range(1, 50)]
    [SerializeField] private int BSPMinimumSpace = 20;

    [Range(1, 50)]
    [SerializeField] private int BSPHoleSize = 5;

    [Range(5, 50)]
    [SerializeField] private int startRadius = 10;

    [SerializeField] private int minimumStartSpace = 3;

    [SerializeField] private int startWidth = 20;
    [SerializeField] private int startHeigth = 20;
    [SerializeField] private int marginIncreaseFull = 15;
    [SerializeField] private int marginIncreaseSmall = 5;
    [SerializeField] private int minimumUncoverTreshold = 20;

    [SerializeField] private int distanceBetweenSpawn = 6;

    private Dictionary<Vector2Int, int> directionsDiscovered = new Dictionary<Vector2Int, int>()
    {
        {Vector2Int.down, 0 },
        {Vector2Int.up, 0 },
        {Vector2Int.left, 0 },
        {Vector2Int.right, 0 },
        {new Vector2Int(1,1), 0 },
        {new Vector2Int(1,-1), 0 },
        {new Vector2Int(-1,1), 0 },
        {new Vector2Int(-1,-1), 0 },
    };

    private int lvOfExpension = 0;
    private float[,] mapArray;
    private float[,] currentMapArray;
    private float[,] coverMapArray;
    private Vector2Int startPosition = Vector2Int.zero;

    private List<Vector2Int> playerBases = new List<Vector2Int>();
    private List<Vector2Int> enemySpawns = new List<Vector2Int>();

    private bool isMapFullyRevealed = false;

    //Mounir addition :3 l'event
    public delegate void BasePlaced(Vector3Int position);
    public static event BasePlaced OnBasePlaced;

    private void Start()
    {
        GenerateMap();
    }

    public Vector2 GetStartPosition()
    {
        return startPosition;
    }

    private bool SetStartPosition()
    {
        if (mapArray == null)
        {
            Debug.LogAssertion("No map array");
            return false;
        }

        if (startRadius > width/2 || startRadius > height/2)
        {
            Debug.LogAssertion("Start radius must not be greater than half the width or height");
            return false;
        }

        

        Vector2Int middle = new Vector2Int(width / 2, height / 2);
        for (int i = 0; i < startRadius; i++)
        {
            for (int j = 0; j < startRadius; j++)
            {


                for (int x = -1; x < 1; x ++)
                {
                    for (int y = -1; y < 1; y ++)
                    {
                        var testX = middle.x + x * i;
                        var testY = middle.y + y * j;
                        if (CheckNeighboors(new Vector2Int(testX, testY), minimumStartSpace, mapArray))
                        {
                            startPosition = new Vector2Int(testX, testY);
                            return true;
                        }
                        
                    }
                }



            }
        }

        return false;



    }

    /// <summary>
    /// Returns false if there are a cell weighting 0f in the radius of the pos
    /// </summary>
    /// <param name="pos"></param>
    /// <param name="radius"></param>
    /// <returns></returns>
    private bool CheckNeighboors(Vector2Int pos, int radius, float[,] mapArray)
    {
        for (int i = 0; i < radius; i++)
        {
            for (int j = 0; j < radius; j++)
            {
                if (mapArray[pos.x + i, pos.y + j] == 0f || mapArray[pos.x - i, pos.y + j] == 0f || mapArray[pos.x + i, pos.y - j] == 0f || mapArray[pos.x - i, pos.y -j] == 0f)
                {
                    return false;
                }
            }
        }
        return true;

    }

    /// <summary>
    /// Generate map array based on parameters
    /// </summary>
    private void GenerateMapArray() {

        switch (genType)
        {
            case GenType.PERLIN:
                mapArray = NoiseGenerator.GetBinaryNoise(NoiseGenerator.GeneratePerlinNoise(width, height, scale), perlinTreshold);
                break;
            case GenType.WORMS:
                mapArray = NoiseGenerator.GeneratePerlinWorms(width, height, scale, wormWidth, wormDistTreshold, new Vector2Int(width / 2, height / 2), nbWorms, wormLength);
                break;
            case GenType.VORONOI:
                mapArray = NoiseGenerator.GetBinaryNoise(NoiseGenerator.GenerateVoronoiNoise(width, height, voronoiScale), voronoiTreshold);
                break;
            case GenType.BSP:
                mapArray = NoiseGenerator.GenerateBinarySpacePartition(width, height, BSPMaxIteration, BSPWallThickness, BSPMinimumSpace, BSPHoleSize);
                break;
        }
    }

    /// <summary>
    /// Generate map array and start position and places tiles to create map
    /// </summary>
    public void GenerateMap()
    {
        isMapFullyRevealed = false;
        lvOfExpension = 0;
        //foreach(var key in directionsDiscovered.Keys)
        //{
        //    directionsDiscovered[key] = 0;
        //}
        tilesManager.ResetTileMap();
        GenerateMapArray();

        while (!SetStartPosition())
        {
            GenerateMapArray();
        }
        //print(startPosition);
        SetInitilialMap();
        ApplyCoverMap();
        SetTileMap(currentMapArray);
        AddEnemySpawn();
        //Mounir addition :3 sera remplacé par un event
        OnBasePlaced?.Invoke((new Vector3Int(startPosition.x, startPosition.y, 0))); 
        //Passe la position de la base pour FlowManager
    }


    /// <summary>
    /// Returns the nb of blank tiles in a rectangle of the map array
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <param name="width"></param>
    /// <param name="height"></param>
    /// <returns></returns>
    private int GetSurfacesOfBlankTile(int x, int y, int width, int height)
    {
        int sum = 0;
        for (int i = x; i < x + width; i++)
        {
            for (int j = y; j< y + height; j++)
            {
                if (i >= 0 && j >= 0 && i < mapArray.GetLength(0) && j < mapArray.GetLength(1))
                {
                    sum += (int)mapArray[i, j];
                }

            }
        }
        return sum;
    }

    /// <summary>
    /// Set the initial size of the map around start position
    /// </summary>
    private void SetInitilialMap()
    {
        if (mapArray != null && startPosition != Vector2Int.zero)
        {
            currentMapArray = new float[width, height];
            coverMapArray = new float[width, height];

            int x = startPosition.x - startWidth / 2;
            int y = startPosition.y - startHeigth / 2;
            for (int i = x; i < x + startWidth; i++)
            {
                for (int j = y; j < y + startHeigth; j++)
                {
                    coverMapArray[i, j] = 1f;
                }
            }
        }
    }

    /// <summary>
    /// Set the tiles according to the map array in argument and start postion
    /// </summary>
    /// <param name="mapArray"></param>
    private void SetTileMap(float[,] mapArray)
    {
        Vector3Int pos = Vector3Int.zero;
        for (int i = 0; i < mapArray.GetLength(0); i++)
        {
            for (int j = 0; j < mapArray.GetLength(1); j++)
            {
                pos.x = i;
                pos.y = j;
                if (startPosition != null && (i == startPosition.x && j == startPosition.y))
                {
                    tilesManager.SetTile(TilesLibrary.TileType.BASE, pos);
                }

                else if (mapArray[i, j] == 0f)
                {
                    tilesManager.SetTile(TilesLibrary.TileType.WALL, pos);
                }
                else if (mapArray[i, j] == 1f)
                {
                    tilesManager.SetTile(TilesLibrary.TileType.BLANK, pos);
                }
            }
        }
    }

    /// <summary>
    /// Copy the values of mapArray onto currentMapArray where coverMapArray = 1
    /// </summary>
    private float ApplyCoverMap()
    {
        float tilesUncovered = 0f;
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j< height; j++)
            {
                if (coverMapArray[i,j] == 2f || coverMapArray[i,j] == 1f)
                {
                    currentMapArray[i, j] = mapArray[i, j];
                    tilesUncovered = coverMapArray[i,j] == 2f ? tilesUncovered + mapArray[i,j] : tilesUncovered;
                }
            }
        }
        return tilesUncovered;
    }


    /// <summary>
    /// Increase the cover map of marginIncreaseSmall in every direction
    /// </summary>
    private void IncreaseCoverMapMargins()
    {
        for (int i = 0; i< width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                int i1 = i + marginIncreaseSmall;
                int i2 = i - marginIncreaseSmall;
                int j1 = j + marginIncreaseSmall;
                int j2 = j - marginIncreaseSmall;
                if (IsValidPosition(i1,j) && coverMapArray[i1, j] == 1f)
                {
                    coverMapArray[i, j] = coverMapArray[i, j] != 1f ? 2f : 1f;
                }
                if (IsValidPosition(i2, j) && coverMapArray[i2,j] == 1f)
                {
                    coverMapArray[i, j] = coverMapArray[i, j] != 1f ? 2f : 1f;
                }
                if (IsValidPosition(i, j1) && coverMapArray[i, j1] == 1f)
                {
                    coverMapArray[i, j] = coverMapArray[i, j] != 1f ? 2f : 1f;
                }
                if (IsValidPosition(i, j2) && coverMapArray[i, j2]== 1f)
                {
                    coverMapArray[i, j] = coverMapArray[i, j] != 1f ? 2f : 1f;
                }
                if (IsValidPosition(i1,j1) && coverMapArray[i1, j1] == 1f)
                {
                    coverMapArray[i, j] = coverMapArray[i, j] != 1f ? 2f : 1f;

                }
                if (IsValidPosition(i1, j2) && coverMapArray[i1, j2] == 1f)
                {
                    coverMapArray[i, j] = coverMapArray[i, j] != 1f ? 2f : 1f;

                }
                if (IsValidPosition(i2, j1) && coverMapArray[i2, j1] == 1f)
                {
                    coverMapArray[i, j] = coverMapArray[i, j] != 1f ? 2f : 1f;

                }
                if (IsValidPosition(i2, j2) && coverMapArray[i2, j2] == 1f)
                {
                    coverMapArray[i, j] = coverMapArray[i, j] != 1f ? 2f : 1f;

                }

            }
        }

    }


    /// <summary>
    /// Test if i,j is a valid index of an array of size width x heigth
    /// </summary>
    /// <param name="i"></param>
    /// <param name="j"></param>
    /// <returns></returns>
    private bool IsValidPosition(int i, int j)
    {
        return (i < width && i >= 0 && j < height && j >= 0);
    }

    /// <summary>
    /// Increase cover map of marginIncreaseFull in the direction in argument 
    /// </summary>
    /// <param name="direction"></param>
    private void IncreaseCoverMap(Vector2Int direction)
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                int i1 = i + direction.x * marginIncreaseFull;
                int j2 = j + direction.y * marginIncreaseFull;
                i1 = Mathf.Clamp(i1, 0, width -1);
                j2 = Mathf.Clamp(j2, 0, height - 1);
                if (coverMapArray[i1,j2] == 1f)
                {
                    coverMapArray[i,j] = coverMapArray[i, j] != 1f ? 2f : 1f;
                }
            }
        }
    }


    /// <summary>
    /// Return the least used direction
    /// </summary>
    /// <returns></returns>
    private Vector2Int ChooseExpensionDirection()
    {
        var minExploredDirection = directionsDiscovered.Aggregate((l, r) => l.Value < r.Value ? l : r).Key;
        directionsDiscovered[minExploredDirection]++;
        return minExploredDirection;

    }
    
    /// <summary>
    /// Increase the map in a direction
    /// </summary>
    public void IncreaseMap()
    {
        //IncreaseCoverMapMargins();
        //ApplyCoverMap();
        //UpdateTileMap(currentMapArray);

        int securityTimer = 0;
        while (!isMapFullyRevealed && ApplyCoverMap() < minimumUncoverTreshold && securityTimer < 8)
        {
            securityTimer++;
            IncreaseCoverMap(ChooseExpensionDirection());
            if (securityTimer == 8)
            {
                isMapFullyRevealed = true;
            }
        }
        securityTimer = 0;
        UpdateTileMap(currentMapArray);
        lvOfExpension++;
        Debug.Log(enemySpawns.Count);
        MoveEnemySpawnPoint(enemySpawns.ElementAt(UnityEngine.Random.Range(0, enemySpawns.Count)));
    }

    /// <summary>
    /// Update the discovered tiles
    /// </summary>
    /// <param name="mapArray"></param>
    private void UpdateTileMap(float[,] mapArray)
    {
        Vector3Int pos = Vector3Int.zero;
        for (int i = 0; i < mapArray.GetLength(0); i++)
        {
            for (int j = 0; j < mapArray.GetLength(1); j++)
            {
                pos.x = i;
                pos.y = j;
      
                if (coverMapArray[i,j] == 2f && mapArray[i, j] == 1f)
                {
                    tilesManager.ClearTile(pos);
                    tilesManager.SetTile(TilesLibrary.TileType.BLANK, pos);
                    coverMapArray[i, j] = 1f;
                }
            }
        }
    }

    

    private bool GenerateNewEnemySpawnPoint()
    {
        int maxDist = distanceBetweenSpawn * (directionsDiscovered.Values.Max() + 1);
        Debug.Log(startPosition);
        

        List<Vector2Int> possiblesPoints = new List<Vector2Int>();

        //getting all valid points around spawn
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2Int candidate = new Vector2Int(x, y);

                if (mapArray[x, y] != 1f)
                    continue;

                if (coverMapArray[x, y] == 0f)
                    continue;

                if (Vector2Int.Distance(candidate, startPosition) < maxDist/2)
                    continue;

                if (Vector2Int.Distance(candidate, startPosition) > maxDist * 2)
                    continue;
                

                bool tooClose = false;

                foreach (Vector2Int spawn in enemySpawns)
                {
                    if (Vector2Int.Distance(candidate, spawn) < distanceBetweenSpawn)
                    {
                        tooClose = true;
                        break;
                    }
                }

                if (tooClose)
                    continue;

                Debug.Log("adding possible :" + candidate);
                possiblesPoints.Add(candidate);
            }
        }

        Debug.Log(possiblesPoints.Count);
        //keeping only point of appropriate distance
        //possiblesPoints = possiblesPoints.Where(p => Vector2Int.Distance(p, startPosition) >= maxDist - 2 && Vector2Int.Distance(p, startPosition) <= maxDist + 2).ToList();

        if (possiblesPoints.Count == 0)
            return false;

        Vector2Int pos = possiblesPoints.ElementAt(UnityEngine.Random.Range(0, possiblesPoints.Count));

       
        Debug.Log("adding :" + pos);
        enemySpawns.Add(pos);
        return true;


    }

    private void MoveEnemySpawnPoint(Vector2Int spawnToRemove)
    {
        if (GenerateNewEnemySpawnPoint())
        {
            enemySpawns.Remove(spawnToRemove);
            RemoveEnemyTile(spawnToRemove);
            PlaceEnemySpawn();
        }
    }

    private void PlaceEnemySpawn()
    {
        foreach (var pos in enemySpawns)
        {
            Vector3Int pos3 = new Vector3Int(pos.x, pos.y, 0);
            Debug.Log("placing : " + pos);
            tilesManager.ClearTile(pos3);
            tilesManager.SetTile(TilesLibrary.TileType.ENEMY_SPAWN, pos3);
        }
    }

    private void RemoveEnemyTile(Vector2Int pos)
    {
        Vector3Int pos3 = new Vector3Int(pos.x, pos.y, 0);
        tilesManager.ClearTile(pos3);
        tilesManager.SetTile(TilesLibrary.TileType.BLANK, pos3);

    }

    public void AddEnemySpawn()
    {
        if(GenerateNewEnemySpawnPoint())
        {
            PlaceEnemySpawn();
        }
    }


}
