using System;
using System.Collections.Generic;
using UnityEngine;

    public class TowerFactory : Factory<TowerCore, TowerType>
    {
 
    static public Dictionary<TowerType, int> towerCost = new Dictionary<TowerType, int>()
    {
        { TowerType.WALL, 5 },
        { TowerType.SHOT, 20 },
        { TowerType.STOMP, 40 }
    };

    static public int GetTowerCost(TowerType type)
    {
        if (towerCost.ContainsKey(type))
            return towerCost[type];
        else
            throw new Exception("Tower type not found in cost dictionary");
    }
 
    }
