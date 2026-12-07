using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Wave", menuName = "Scriptable Objects/Wave")]
public class Wave : ScriptableObject
{
    public List<Wave> waves = new List<Wave>();

    public EnemyType enemyType;
    public int nbEnemies;
    public float duration;
    public bool simultaneous;

    public float GetDuration()
    {
        float total = 0f;
        if (waves.Count == 0)
        {
            return duration;
        }
        foreach(var wave in waves)
        {
            total += wave.GetDuration();
        }
        return total;

    }

    public int GetNbEnemies()
    {
        int total = 0;
        if(waves.Count == 0)
        {
            return nbEnemies;
        }
        foreach(var wave in waves)
        {
            total += wave.GetNbEnemies();
        }
        return total;
    }
}
