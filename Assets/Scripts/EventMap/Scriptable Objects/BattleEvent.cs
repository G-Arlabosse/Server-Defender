using UnityEngine;

[CreateAssetMenu(fileName = "BattleEvent", menuName = "Scriptable Objects/BattleEvent")]
public class BattleEvent : Event
{
    public Wave level;
    public DifficultyType difficultyType;
    public int nbSpawner;
    public float TotalDuration()
    {
        float duration = 0f;
        foreach(var wave in level.waves)
        {
            duration += wave.GetDuration();
        }
        return duration;
    }
    
    public int TotalEnemies()
    {
        int enemies = 0;
        foreach(var wave in level.waves)
        {
            enemies += wave.GetNbEnemies();
        }
        return enemies;
    }
}
