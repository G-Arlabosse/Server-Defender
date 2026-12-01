using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TilesLibrary : MonoBehaviour
{
    
    /// <summary>
    /// Different type of Tiles
    /// <list type="bullet">
    /// <item>
    /// NONE -> Not to be use, default parameter
    /// </item>
    /// <item> 
    /// BLANK -> Tile with nothing on it
    /// </item>
    /// <item>
    /// WALL -> Tile with something that does nothing on it
    /// </item>
    /// <item>
    /// TOWER -> Tile with a tower on it
    /// </item>
    /// <item>
    /// BASE -> Tile with the base on it
    /// </item>
    /// <item>
    /// ENEMY_SPAWN -> Tile with an enemy spawner on it
    /// </item>
    /// </list>
    /// </summary>
    public enum TileType {NONE, BLANK, WALL, TOWER, BASE, ENEMY_SPAWN}
    /// <summary>
    /// Number of type in the enum TileType above.
    /// Need to be incremented each time a new Tile type is added
    /// </summary>
    private const int MAX_TILE_TYPE = 6;

    /// <summary>
    /// Input to create tiles
    /// </summary>
    [Serializable]
    private class TileUnitInput
    {
        public TileType id;
        public GameObject gameObject;
        public bool canBeCross;
    }

    public class TileServerDefender : Tile
    {
        public bool canBeCross;
        public TileType id;
    }


    /// <summary>
    /// List of the tiles used in the TilesManager
    /// </summary>
    /// <param name="TileDictionary"></param>
    /// <typeparam name="TileUnitInput"></typeparam>
    /// <returns></returns>
    [SerializeField] private List<TileUnitInput> tiles = new List<TileUnitInput>();
    static private Dictionary<TileType, TileServerDefender> TileDictionary = new Dictionary<TileType, TileServerDefender>();
    
    private int lastNum = 0;

    /// <summary>
    /// Create a new TileServerDefender with the parameter
    /// </summary>
    /// <param name="gameObject"></param>
    /// <param name="canBeCross"></param>
    /// <param name="id"></param>
    /// <returns></returns>
    static public TileServerDefender createTile(GameObject gameObject, bool canBeCross, TileType id)
    {
        TileServerDefender newTile = ScriptableObject.CreateInstance<TileServerDefender>();
        newTile.gameObject = gameObject;
        newTile.id = id;
        newTile.canBeCross = canBeCross;

        return newTile;
    }

    /// <summary>
    /// Code executing when a change is made on the editor
    /// </summary>
    private void OnValidate()
    {  

        int nmbTile = tiles.Count;

        if (nmbTile > MAX_TILE_TYPE)
        {
            while (tiles.Count > MAX_TILE_TYPE)
            {
                tiles.RemoveAt(MAX_TILE_TYPE);
            }
            return;
        }

        if (lastNum + 1 == nmbTile)
        {
            TileType newType = (TileType) (nmbTile - 1);
            tiles[nmbTile - 1].id = newType;
            GameObject tileGameObject = tiles[nmbTile - 1].gameObject;
            bool newCanBeCross = tiles[nmbTile - 1].canBeCross;

            TileDictionary[newType] = createTile(tileGameObject, newCanBeCross, newType);

        }
        else
        {
            TileDictionary = new Dictionary<TileType, TileServerDefender>();
            foreach (TileUnitInput tileUnit in tiles)
            {
                if (tileUnit.id == TileType.NONE)
                    tileUnit.gameObject = null;

                TileDictionary[tileUnit.id] = createTile(tileUnit.gameObject, tileUnit.canBeCross, tileUnit.id);
            }
        }

        lastNum = nmbTile;
    }

    
    private void Awake()
    {

        int nmbTile = tiles.Count;

        if (nmbTile > MAX_TILE_TYPE)
        {
            while (tiles.Count > MAX_TILE_TYPE)
            {
                tiles.RemoveAt(MAX_TILE_TYPE);
            }
            return;
        }

        if (lastNum + 1 == nmbTile)
        {
            TileType newType = (TileType)(nmbTile - 1);
            tiles[nmbTile - 1].id = newType;
            GameObject tileGameObject = tiles[nmbTile - 1].gameObject;
            bool newCanBeCross = tiles[nmbTile - 1].canBeCross;

            TileDictionary[newType] = createTile(tileGameObject, newCanBeCross, newType);

        }
        else
        {
            TileDictionary = new Dictionary<TileType, TileServerDefender>();
            foreach (TileUnitInput tileUnit in tiles)
            {
                if (tileUnit.id == TileType.NONE)
                    tileUnit.gameObject = null;

                TileDictionary[tileUnit.id] = createTile(tileUnit.gameObject, tileUnit.canBeCross, tileUnit.id);
            }
        }

        lastNum = nmbTile;
    }
    /// <summary>
    /// Return the tile object having the id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    static public TileServerDefender GetTile(TileType id)
    {
        //Assert.IsTrue(TileDictionary.ContainsKey(id));

        return TileDictionary[id];
    }

    
}
